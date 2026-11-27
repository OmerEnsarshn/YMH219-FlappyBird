namespace YMH219.FlappyBird;

internal enum GameStatus { Ready, Running, GameOver }

internal sealed class Bird
{
    public Rectangle Bounds { get; private set; }
    public float VerticalVelocity { get; private set; }

    public void Reset(int y)
    {
        Bounds = new Rectangle(140, y, 34, 26);
        VerticalVelocity = 0;
    }

    public void Flap() => VerticalVelocity = -8.5f;

    public void Update(float gravity)
    {
        VerticalVelocity += gravity;
        Bounds = new Rectangle(Bounds.X, Bounds.Y + (int)VerticalVelocity, Bounds.Width, Bounds.Height);
    }
}

internal sealed class PipeObstacle
{
    public const int Width = 72;
    public const int GapHeight = 155;
    public int X { get; private set; }
    public int GapTop { get; private set; }
    public bool Scored { get; private set; }
    public Rectangle TopBounds => new(X, 0, Width, GapTop);
    public Rectangle BottomBounds { get; private set; }

    public void Reset(int x, int gapTop, int canvasHeight)
    {
        X = x;
        GapTop = gapTop;
        BottomBounds = new Rectangle(X, GapTop + GapHeight, Width, Math.Max(0, canvasHeight - GapTop - GapHeight));
        Scored = false;
    }

    public void Move(int speed, int canvasHeight)
    {
        X -= speed;
        BottomBounds = new Rectangle(X, GapTop + GapHeight, Width, Math.Max(0, canvasHeight - GapTop - GapHeight));
    }

    public void MarkScored() => Scored = true;
}

internal sealed class GameState
{
    public const int GroundHeight = 42;
    private const float Gravity = 0.55f;
    private const int PipeSpacing = 310;
    private readonly Random random = new();

    public Bird Bird { get; } = new();
    public List<PipeObstacle> Pipes { get; } = [];
    public GameStatus Status { get; private set; } = GameStatus.Ready;
    public int Score { get; private set; }
    public int Speed { get; } = 4;

    public void Reset(int width, int height)
    {
        Status = GameStatus.Ready;
        Score = 0;
        Bird.Reset(Math.Max(40, height / 2 - 20));
        Pipes.Clear();
        AddPipe(width + 80, height);
        AddPipe(width + 80 + PipeSpacing, height);
    }

    public void Start() => Status = GameStatus.Running;

    public void Update(Size canvasSize)
    {
        if (Status != GameStatus.Running) return;
        Bird.Update(Gravity);
        foreach (var pipe in Pipes) pipe.Move(Speed, canvasSize.Height);
        RepositionOffscreenPipes(canvasSize);
        CheckScoreAndCollision(canvasSize);
    }

    public void Draw(Graphics graphics, Size canvasSize)
    {
        graphics.Clear(Color.FromArgb(135, 206, 235));
        using var cloudBrush = new SolidBrush(Color.FromArgb(150, Color.White));
        graphics.FillEllipse(cloudBrush, 50, 45, 130, 35);
        graphics.FillEllipse(cloudBrush, 420, 85, 170, 42);

        using var pipeBrush = new SolidBrush(Color.FromArgb(70, 170, 70));
        using var pipeBorder = new Pen(Color.FromArgb(35, 110, 40), 3);
        foreach (var pipe in Pipes)
        {
            graphics.FillRectangle(pipeBrush, pipe.TopBounds);
            graphics.DrawRectangle(pipeBorder, pipe.TopBounds);
            graphics.FillRectangle(pipeBrush, pipe.BottomBounds);
            graphics.DrawRectangle(pipeBorder, pipe.BottomBounds);
        }

        using var birdBrush = new SolidBrush(Color.Gold);
        using var birdBorder = new Pen(Color.DarkGoldenrod, 2);
        graphics.FillEllipse(birdBrush, Bird.Bounds);
        graphics.DrawEllipse(birdBorder, Bird.Bounds);
        graphics.FillEllipse(Brushes.White, Bird.Bounds.X + 20, Bird.Bounds.Y + 5, 9, 9);
        graphics.FillEllipse(Brushes.Black, Bird.Bounds.X + 24, Bird.Bounds.Y + 8, 4, 4);

        using var groundBrush = new SolidBrush(Color.FromArgb(190, 150, 70));
        graphics.FillRectangle(groundBrush, 0, canvasSize.Height - GroundHeight, canvasSize.Width, GroundHeight);
        using var grassBrush = new SolidBrush(Color.FromArgb(80, 170, 60));
        graphics.FillRectangle(grassBrush, 0, canvasSize.Height - GroundHeight, canvasSize.Width, 8);

        if (Status == GameStatus.GameOver)
        {
            using var overlay = new SolidBrush(Color.FromArgb(100, Color.Black));
            graphics.FillRectangle(overlay, 0, 0, canvasSize.Width, canvasSize.Height);
            using var titleFont = new Font("Segoe UI", 28, FontStyle.Bold);
            using var subtitleFont = new Font("Segoe UI", 12);
            DrawCentered(graphics, "GAME OVER", titleFont, Brushes.White, canvasSize.Width, canvasSize.Height / 2 - 45);
            DrawCentered(graphics, "Yeni Oyun düğmesine bas veya SPACE ile yeniden başla", subtitleFont, Brushes.White, canvasSize.Width, canvasSize.Height / 2 + 5);
        }
    }

    private void AddPipe(int x, int canvasHeight)
    {
        var pipe = new PipeObstacle();
        pipe.Reset(x, RandomGap(canvasHeight), canvasHeight);
        Pipes.Add(pipe);
    }

    private void RepositionOffscreenPipes(Size canvasSize)
    {
        foreach (var pipe in Pipes.Where(p => p.X + PipeObstacle.Width < 0))
        {
            pipe.Reset(Pipes.Max(p => p.X) + PipeSpacing, RandomGap(canvasSize.Height), canvasSize.Height);
        }
    }

    private int RandomGap(int canvasHeight)
    {
        var minGapTop = 55;
        var maxGapTop = Math.Max(minGapTop + 1, canvasHeight - GroundHeight - PipeObstacle.GapHeight - 55);
        return random.Next(minGapTop, maxGapTop);
    }

    private void CheckScoreAndCollision(Size canvasSize)
    {
        if (Bird.Bounds.Bottom >= canvasSize.Height - GroundHeight || Bird.Bounds.Top <= 0)
        {
            Status = GameStatus.GameOver;
            return;
        }

        foreach (var pipe in Pipes)
        {
            if (!pipe.Scored && pipe.X + PipeObstacle.Width < Bird.Bounds.Left)
            {
                pipe.MarkScored();
                Score++;
            }

            if (Bird.Bounds.IntersectsWith(pipe.TopBounds) || Bird.Bounds.IntersectsWith(pipe.BottomBounds))
            {
                Status = GameStatus.GameOver;
                return;
            }
        }
    }

    private static void DrawCentered(Graphics graphics, string text, Font font, Brush brush, int width, int y)
    {
        var size = graphics.MeasureString(text, font);
        graphics.DrawString(text, font, brush, (width - size.Width) / 2, y);
    }
}
