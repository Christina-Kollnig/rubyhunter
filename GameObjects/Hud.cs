using BGD;
using SFML.Graphics;
using SFML.System;

internal class Hud : GameObject
{
    private Text titleText;
    private Text instructionText;
    private Text escHintText;
    private Text highscoreText;
    private Text scoreText;
    private Text gameOverText;

    private const string HighscorePrefix = "Highscore: ";
    private const string ScorePrefix = "Aktuell: ";

    public Hud()
    {
        var arialPath = OperatingSystem.IsWindows()
            ? "C:/Windows/Fonts/arial.ttf"
            : "/System/Library/Fonts/Supplemental/Arial.ttf";
        AssetManager.LoadFont("Arial", arialPath);

        titleText = new Text(Game.TITLE, AssetManager.Fonts["Arial"]);
        titleText.CharacterSize = 36;
        titleText.FillColor = Color.White;
        titleText.OutlineColor = Color.Black;
        titleText.OutlineThickness = 2;

        instructionText = new Text("Sammle so viele Rubine wie du kannst", AssetManager.Fonts["Arial"]);
        instructionText.CharacterSize = 20;
        instructionText.FillColor = Color.White;
        instructionText.OutlineColor = Color.Black;
        instructionText.OutlineThickness = 1;

        escHintText = new Text("Drücke ESC zum Beenden", AssetManager.Fonts["Arial"]);
        escHintText.CharacterSize = 20;
        escHintText.FillColor = Color.White;
        escHintText.OutlineColor = Color.Black;
        escHintText.OutlineThickness = 1;

        highscoreText = new Text(HighscorePrefix + "0", AssetManager.Fonts["Arial"]);
        scoreText = new Text(ScorePrefix + "0", AssetManager.Fonts["Arial"]);

        highscoreText.CharacterSize = scoreText.CharacterSize = 24;
        highscoreText.FillColor = scoreText.FillColor = Color.White;
        highscoreText.OutlineColor = scoreText.OutlineColor = Color.Black;
        highscoreText.OutlineThickness = scoreText.OutlineThickness = 1;

        gameOverText = new Text("Game Over", AssetManager.Fonts["Arial"]);
        gameOverText.CharacterSize = 40;
        gameOverText.FillColor = Color.Yellow;
        gameOverText.OutlineColor = Color.Red;
        gameOverText.OutlineThickness = 3;
        Origin =
            new Vector2f(gameOverText.GetLocalBounds().Width / 2,
        gameOverText.GetLocalBounds().Height / 2);
        gameOverText.Position = new Vector2f(Game.WIDTH / 2f, Game.HEIGHT / 2f);

        LayoutScreenSpaceElements();
    }

    private void LayoutScreenSpaceElements()
    {
        var board = Game.BoardRect;

        var titleBounds = titleText.GetLocalBounds();
        var titleY = board.Top / 2f - titleBounds.Height / 2f - 20;
        titleText.Position = new Vector2f(
            (Game.ScreenWidth - titleBounds.Width) / 2f,
            titleY);

        var instructionBounds = instructionText.GetLocalBounds();
        instructionText.Position = new Vector2f(
            (Game.ScreenWidth - instructionBounds.Width) / 2f,
            titleY + titleBounds.Height + 20);

        var escHintBounds = escHintText.GetLocalBounds();
        escHintText.Position = new Vector2f(
            (Game.ScreenWidth - escHintBounds.Width) / 2f,
            board.Top + board.Height + (board.Top / 2f) - escHintBounds.Height / 2f);

        highscoreText.Position = new Vector2f(100, board.Top);
        scoreText.Position = new Vector2f(100, board.Top + 34);
    }

    public override void Update(float deltaTime) { }

    public override void Draw(RenderTarget target)
    {
        target.Draw(titleText);
        target.Draw(instructionText);
        target.Draw(escHintText);
        target.Draw(highscoreText);
        target.Draw(scoreText);
    }

    public void SetHighScoreText(string text)
    {
        highscoreText.DisplayedString = HighscorePrefix + text;
    }

    public void SetCurrentScoreText(string text)
    {
        scoreText.DisplayedString = ScorePrefix + text;
    }
}
