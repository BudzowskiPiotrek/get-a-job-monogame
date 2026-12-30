namespace GetAJob.Core.Domain;

public sealed class Counter : IContainer
{
    public Counter(Vec2 position, float width, float height)
    {
        if (width <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Counter width must be positive.");
        }

        if (height <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Counter depth must be positive.");
        }

        Position = position;
        Width = width;
        Height = height;
    }

    public Vec2 Position { get; set; }

    public float Width { get; }

    public float Height { get; }

    public Inventory Inventory { get; } = new(
        GameSettings.ContainerInventoryColumns,
        GameSettings.ContainerInventoryRows);

    public Rect Bounds => new(Position.X, Position.Y, Width, Height);
}
