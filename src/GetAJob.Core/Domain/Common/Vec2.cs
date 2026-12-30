namespace GetAJob.Core.Domain.Common;

public readonly record struct Vec2(float X, float Y)
{
    public static Vec2 Zero => new(0f, 0f);

    public float Length => MathF.Sqrt((X * X) + (Y * Y));

    public Vec2 Normalized()
    {
        var length = Length;
        return length > 0f ? new Vec2(X / length, Y / length) : Zero;
    }

    public static Vec2 operator +(Vec2 left, Vec2 right) => new(left.X + right.X, left.Y + right.Y);

    public static Vec2 operator -(Vec2 left, Vec2 right) => new(left.X - right.X, left.Y - right.Y);

    public static Vec2 operator *(Vec2 value, float scalar) => new(value.X * scalar, value.Y * scalar);

    public static Vec2 operator *(float scalar, Vec2 value) => value * scalar;
}
