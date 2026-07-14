using BGD;
using SFML.Graphics;
using SFML.System;

internal class Projectile : GameObject
{
    private const float ANIMATION_SPEED = 8f;
    private const int TILING_X = 6;

    public IntRect CollisionRect { get; private set; }

    private readonly Sprite animatedSprite;
    private float animationTime;

    private Vector2f movementSpeed;
    private Vector2i ColliderSize = new Vector2i(25,25);

    public Projectile(Vector2f position, Vector2f movementSpeed)
    {
        AssetManager.LoadTexture("Projectile", @"./Assets/projectile.png");
        animatedSprite = new Sprite(AssetManager.Textures["Projectile"]);
        animatedSprite.TextureRect =
            new IntRect(0,
                0,
                animatedSprite.TextureRect.Width / TILING_X,
                animatedSprite.TextureRect.Height);
        
        Scale = new Vector2f(0.1f, 0.1f);
        Origin = new Vector2f(277, 242);
        Position=position;
        Rotation = Utils.AngleBetween(new Vector2f(1, 0), movementSpeed).ToDegrees();
        if (movementSpeed.Y < 0)
            Rotation *= -1;
        this.movementSpeed = movementSpeed;
        
        UpdateTransform();
        UpdateCollider();
    }

    public override void Draw(RenderTarget target)
    {
        DoAnimation();

        target.Draw(animatedSprite);
    }

    public override void Update(float deltaTime)
    {
        Position+=movementSpeed*deltaTime;

        UpdateTransform();

        UpdateCollider();

        animationTime += deltaTime * ANIMATION_SPEED;

    }

    private void UpdateTransform()
    {
        animatedSprite.Origin = Origin;
        animatedSprite.Position = Position;
        animatedSprite.Rotation = Rotation;
        animatedSprite.Scale = Scale;
    }

      private void UpdateCollider()
    {
          CollisionRect =
            new IntRect(
                (int) Position.X - ColliderSize.X / 2 ,
                (int) Position.Y - ColliderSize.Y / 2,
                (int) ColliderSize.X,
                (int) ColliderSize.Y);
    }

    private void DoAnimation()
    {
        var animationFrame = (int)animationTime % TILING_X;

        animatedSprite.TextureRect = new IntRect
        {
            Left = animationFrame * animatedSprite.TextureRect.Width,
            Top = 0,
            Width = animatedSprite.TextureRect.Width,
            Height = animatedSprite.TextureRect.Height
        };
    }
}