using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace BGD;

internal partial class Game
{
    internal const string TITLE = "Ruby Hunter";
    public const int WIDTH = 640;
    public const int HEIGHT = 640;

    internal static int ScreenWidth { get; private set; }
    internal static int ScreenHeight { get; private set; }
    internal static FloatRect BoardRect { get; private set; }

    private static readonly Color BG_COLOR = new(50, 50, 50);

    private const int DIFFICULTY_SCORE_CAP = 20;
    private const float MIN_INTERVAL_SCALE = 0.35f;
    private const float MAX_SPEED_SCALE = 1.6f;

    private Player player;
    private int score = 0;
    private int highscore = 0;
    private Hud hud;

    private List<GameObject> gameObjects;
    private List<ProjectileEmitter> projectileEmitters = new List<ProjectileEmitter>();
    private CrystalSpawner crystalSpawner;

    private readonly VideoMode mode = VideoMode.DesktopMode;
    private readonly RenderWindow window;
    private readonly RenderTexture gameCanvas = new(WIDTH, HEIGHT);
    private readonly Sprite gameCanvasSprite;
    private readonly Clock clock = new();

    public Game()
    {
        window = new RenderWindow(mode, TITLE, Styles.Fullscreen);

        window.SetVerticalSyncEnabled(true);

        var windowSize = window.Size;
        float marginX = (windowSize.X - WIDTH) / 2f;
        float marginY = (windowSize.Y - HEIGHT) / 2f;

        gameCanvasSprite = new Sprite(gameCanvas.Texture);
        gameCanvasSprite.Position = new Vector2f(marginX, marginY);

        ScreenWidth = (int)windowSize.X;
        ScreenHeight = (int)windowSize.Y;
        BoardRect = new FloatRect(marginX, marginY, WIDTH, HEIGHT);

        window.Closed += (sender, args) => { window.Close(); };

        window.KeyPressed += CloseGame;
    }

    private void CloseGame(object sender, KeyEventArgs e)
    {
        if (e.Code == Keyboard.Key.Escape) window?.Close();
    }

    private void ShutDown()
    {
        HighscoreParser parser = new HighscoreParser();
        parser.WriteFile(highscore);
    }

    private void Initialize()
    {
        HighscoreParser parser = new HighscoreParser();
        highscore = parser.ReadFile();

        InputManager.Instance.Initialize(window);

        DebugDraw.Instance.Initialize(gameCanvas);

        gameObjects = new List<GameObject>();

        player = new Player();
        player.Position = new Vector2f(Game.WIDTH / 2, Game.HEIGHT / 2);
        gameObjects.Add(player);

        ProjectileEmitter projectileEmitter = new ProjectileEmitter();
        projectileEmitter.Position = new Vector2f(160f, 160f);
        projectileEmitter.SetupShootDirections(true, true, true, true);
        projectileEmitter.SetInterval(2.0f);

        projectileEmitters.Add(projectileEmitter);
        gameObjects.Add(projectileEmitter);
        projectileEmitter = null;

        projectileEmitter = new ProjectileEmitter();
        projectileEmitter.Position = new Vector2f(480f, 480f);
        projectileEmitter.SetupShootDirections(true, true, true, true);
        projectileEmitter.SetInterval(2.0f);

        projectileEmitters.Add(projectileEmitter);
        gameObjects.Add(projectileEmitter);

        hud = new Hud();
        gameObjects.Add(hud);

        crystalSpawner = new CrystalSpawner();
        gameObjects.Add(crystalSpawner);

        AssetManager.LoadSound("GameOver", @"./Assets/GameOver.wav");
        AssetManager.LoadSound("Collect", @"./Assets/collect.wav");
        AssetManager.LoadSound("FireSpawn", @"./Assets/fire.wav");

        AssetManager.LoadMusic("MusicTrack", @"./Assets/musicTrack.ogg");

        AssetManager.Music["MusicTrack"].Play();

        hud.SetHighScoreText(highscore.ToString());
    }

    public void Run()
    {
        Initialize();

        while (window.IsOpen)
        {
            var deltaTime = clock.Restart().AsSeconds();

            HandleEvents();
            Update(deltaTime);
            Draw();
        }

        ShutDown();
    }

    private void HandleEvents()
    {
        window.DispatchEvents();
        Joystick.Update();
    }

    private void Draw()
    {
        gameCanvas.Clear(BG_COLOR);

        DrawFloor(new Vector2f(0, 0),
            new Vector2i(10, 10),
            new Vector2i(64, 64));

        foreach (var gameObject in gameObjects)
            if (gameObject != hud)
                gameObject.Draw(gameCanvas);

        gameCanvas.Display();

        window.Clear(BG_COLOR);
        window.Draw(gameCanvasSprite);
        hud.Draw(window);

        window.Display();
    }

    private void DrawFloor(
        Vector2f position,
        Vector2i tiles,
        Vector2i tileSize
    )
    {
        for (var x = 0; x < tiles.X; x++)
            for (var y = 0; y < tiles.Y; y++)
            {
                var tilepos =
                    new Vector2f(position.X + (x * tileSize.X),
                        position.Y + (y * tileSize.Y));
                DebugDraw.Instance.DrawRectangle(tilepos,
                    tileSize.X,
                    tileSize.Y,
                    (x + y) % 2 == 0 ? Color.White : Color.Black);
            }
    }

    private void Update(float deltaTime)
    {
        hud.SetCurrentScoreText(score.ToString());

        ApplyDifficulty();

        foreach (var gameObject in gameObjects) gameObject.Update(deltaTime);

        foreach (ProjectileEmitter emitter in projectileEmitters)
        {
            foreach (Projectile p in emitter.Projectiles)
            {
                if (p.CollisionRect.Intersects(player.CollisionRect))
                {
                    AssetManager.Sounds["GameOver"].Play();

                    RespawnPlayer();
                }
            }
        }

        foreach (Crystal c in crystalSpawner.Crystals)
        {
            if (c.CollisionRect.Intersects(player.CollisionRect))
            {
                AssetManager.Sounds["Collect"].Play();
                crystalSpawner.RemoveCrystal(c);
                AddScore();
            }
        }

        CheckAreaBorders();

        InputManager.Instance.Update();
    }

    private void ApplyDifficulty()
    {
        float t = Math.Clamp(score / (float)DIFFICULTY_SCORE_CAP, 0f, 1f);
        float intervalScale = 1f - t * (1f - MIN_INTERVAL_SCALE);
        float speedScale = 1f + t * (MAX_SPEED_SCALE - 1f);

        foreach (ProjectileEmitter emitter in projectileEmitters)
            emitter.SetDifficulty(intervalScale, speedScale);
    }

    private void CheckAreaBorders()
    {
        int left = 0;
        int top = 0;
        int right = WIDTH;
        int bottom = HEIGHT;

        if (player.Position.Y > bottom)
            player.Position = new Vector2f(player.Position.X, bottom);

        if (player.Position.Y < top + player.CollisionRect.Height)
            player.Position = new Vector2f(player.Position.X, top + player.CollisionRect.Height);

        if (player.Position.X > right - (player.CollisionRect.Width / 2))
            player.Position = new Vector2f(right - (player.CollisionRect.Width / 2), player.Position.Y);

        if (player.Position.X < left + (player.CollisionRect.Width / 2))
            player.Position = new Vector2f(left + (player.CollisionRect.Width / 2), player.Position.Y);

    }

    private void RespawnPlayer()
    {
        if (score > highscore)
        {
            highscore = score;
            hud.SetHighScoreText(score.ToString());
        }

        score = 0;
        player.Position = new Vector2f(Game.WIDTH / 2, Game.HEIGHT / 2);
    }

    private void AddScore()
    {
        score++;
    }
}
