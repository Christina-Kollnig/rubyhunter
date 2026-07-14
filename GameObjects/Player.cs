using BGD;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

internal class Player : GameObject
{
    private const float ANIMATION_SPEED = 8f;
    private const int TILING_X = 6;
    private const int TILING_Y = 4;
    private const float SPRITE_SCALE = 0.3f;

    public IntRect CollisionRect { get; private set; }

    private readonly Sprite animatedSprite;
    private float animationTime;
    private Animationtype animationType = Animationtype.Down;
    private bool isMoving;

    private Vector2i colliderSize = new Vector2i(44, 56);
    private readonly float movementSpeed = 150.0f;

    public Player()
    {
        AssetManager.LoadTexture("Character", @"./Assets/goblin-female-spritesheet.png");
        animatedSprite = new Sprite(AssetManager.Textures["Character"]);
        Scale = new Vector2f(SPRITE_SCALE, SPRITE_SCALE);
        animatedSprite.Position = new Vector2f(0, 0);

        animatedSprite.TextureRect =
            new IntRect(0,
                0,
                animatedSprite.TextureRect.Width / TILING_X,
                animatedSprite.TextureRect.Height / TILING_Y);

        Origin = new Vector2f(128, 220);

        UpdateTransform();
        UpdateCollider();
    }

    public IntRect PlayerCollisionRect { get; private set; }

    public override void Draw(RenderTarget target)
    {
        DoAnimation();

        target.Draw(animatedSprite);
    }

    public override void Update(float deltaTime)
    {
        UpdateTransform();
        UpdateCollider();

        isMoving = false;
        HandleInput(deltaTime);

        animationTime += deltaTime * ANIMATION_SPEED;

        PlayerCollisionRect =
            new IntRect((int) Position.X,
                (int) Position.Y,
                (int) animatedSprite.GetGlobalBounds().Width,
                (int) animatedSprite.GetGlobalBounds().Height);
    }

    private void UpdateTransform()
    {
        animatedSprite.Position = Position;
        animatedSprite.Rotation = Rotation;
        animatedSprite.Scale = Scale;
        animatedSprite.Origin = Origin;
    }

    private void UpdateCollider()
    {
        CollisionRect =
            new IntRect(
                (int) Position.X - colliderSize.X / 2,
                (int) Position.Y - colliderSize.Y,
                (int) colliderSize.X,
                (int) colliderSize.Y);
    }

    private void HandleInput(float deltaTime)
    {
        if (InputManager.Instance.GetKeyPressed(Keyboard.Key.W) || InputManager.Instance.GetKeyPressed(Keyboard.Key.Up))
        {
            animationType = Animationtype.Up;
            isMoving = true;
            Position -= new Vector2f(0, 1) * movementSpeed * deltaTime;
        }

        if (InputManager.Instance.GetKeyPressed(Keyboard.Key.A) || InputManager.Instance.GetKeyPressed(Keyboard.Key.Left))
        {
            animationType = Animationtype.Left;
            isMoving = true;
            Position -= new Vector2f(1, 0) * movementSpeed * deltaTime;
        }

        if (InputManager.Instance.GetKeyPressed(Keyboard.Key.S) || InputManager.Instance.GetKeyPressed(Keyboard.Key.Down))
        {
            animationType = Animationtype.Down;
            isMoving = true;
            Position += new Vector2f(0, 1) * movementSpeed * deltaTime;
        }

        if (InputManager.Instance.GetKeyPressed(Keyboard.Key.D) || InputManager.Instance.GetKeyPressed(Keyboard.Key.Right))
        {
            animationType = Animationtype.Right;
            isMoving = true;
            Position += new Vector2f(1, 0) * movementSpeed * deltaTime;
        }
    }

    private void DoAnimation()
    {
        var animationFrame = isMoving ? (int)(animationTime % TILING_X) : 0;

        animatedSprite.TextureRect = new IntRect
        {
            Left = animationFrame * animatedSprite.TextureRect.Width,
            Top = (int)animationType * animatedSprite.TextureRect.Height,
            Width = animatedSprite.TextureRect.Width,
            Height = animatedSprite.TextureRect.Height
        };
    }
}
