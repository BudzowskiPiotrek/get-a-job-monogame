namespace GetAJob.Core.Domain;

public sealed class Player
{
    public Player(Vec2 position, float size)
    {
        if (size <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Player size must be positive.");
        }

        Position = position;
        Size = size;
    }

    public Vec2 Position { get; set; }

    public float Size { get; }

    public Rect Bounds => new(Position.X, Position.Y, Size, Size);
}
