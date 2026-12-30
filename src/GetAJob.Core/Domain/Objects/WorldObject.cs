using GetAJob.Core.Domain.Common;

namespace GetAJob.Core.Domain.Objects;

public abstract class WorldObject
{
    protected WorldObject(Vec2 position, float width, float height)
    {
        if (width <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Object width must be positive.");
        }

        if (height <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Object height must be positive.");
        }

        Position = position;
        Width = width;
        Height = height;
    }

    public Vec2 Position { get; set; }

    public float Width { get; }

    public float Height { get; }

    public Rect Bounds => new(Position.X, Position.Y, Width, Height);
}
