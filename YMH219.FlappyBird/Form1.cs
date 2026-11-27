namespace YMH219.FlappyBird;

public partial class Form1 : Form
{
    private readonly System.Windows.Forms.Timer gameTimer = new() { Interval = 20 };
    private readonly GameCanvas gameCanvas = new();
    private readonly Label scoreLabel = new();
    private readonly Label statusLabel = new();
    private readonly Button restartButton = new();
    private readonly GameState game = new();

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
        gameTimer.Tick += GameTimer_Tick;
        KeyDown += Form1_KeyDown;
        Shown += (_, _) => ResetGame();
    }

    private void BuildInterface()
    {
        Text = "YMH219 Flappy Bird";
        ClientSize = new Size(820, 620);
        MinimumSize = new Size(820, 620);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        var topBar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(30, 55, 80) };
        scoreLabel.AutoSize = true;
        scoreLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        scoreLabel.ForeColor = Color.White;
        scoreLabel.Location = new Point(20, 18);
        statusLabel.AutoSize = true;
        statusLabel.Font = new Font("Segoe UI", 10);
        statusLabel.ForeColor = Color.WhiteSmoke;
        statusLabel.Location = new Point(170, 23);
        restartButton.Text = "Yeni Oyun";
        restartButton.AutoSize = true;
        restartButton.Location = new Point(690, 18);
        restartButton.Click += (_, _) => ResetGame();
        topBar.Controls.AddRange([scoreLabel, statusLabel, restartButton]);

        gameCanvas.Dock = DockStyle.Fill;
        gameCanvas.Paint += GameCanvas_Paint;
        Controls.Add(gameCanvas);
        Controls.Add(topBar);
    }

    private void ResetGame()
    {
        game.Reset(gameCanvas.ClientSize.Width, gameCanvas.ClientSize.Height);
        gameTimer.Stop();
        gameCanvas.Focus();
        UpdateStatus();
        gameCanvas.Invalidate();
    }

    private void StartGame()
    {
        if (game.Status == GameStatus.GameOver) ResetGame();
        game.Start();
        gameTimer.Start();
        UpdateStatus();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is not (Keys.Space or Keys.Up)) return;
        e.SuppressKeyPress = true;
        if (game.Status != GameStatus.Running) StartGame();
        game.Bird.Flap();
        gameCanvas.Invalidate();
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        game.Update(gameCanvas.ClientSize);
        if (game.Status == GameStatus.GameOver) gameTimer.Stop();
        UpdateStatus();
        gameCanvas.Invalidate();
    }

    private void UpdateStatus()
    {
        scoreLabel.Text = $"Skor: {game.Score}";
        statusLabel.Text = game.Status switch
        {
            GameStatus.Ready => "Hazır - başlamak için SPACE veya ↑ tuşuna bas",
            GameStatus.Running => "Uçmak için SPACE / ↑",
            GameStatus.GameOver => "GAME OVER - Yeni Oyun veya SPACE ile tekrar başla",
            _ => string.Empty
        };
    }

    private void GameCanvas_Paint(object? sender, PaintEventArgs e) => game.Draw(e.Graphics, gameCanvas.ClientSize);
}

internal sealed class GameCanvas : Panel
{
    public GameCanvas()
    {
        DoubleBuffered = true;
        TabStop = true;
        BackColor = Color.SkyBlue;
    }
}
