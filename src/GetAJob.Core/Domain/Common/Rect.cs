namespace GetAJob.Core.Domain.Common;

public readonly record struct Rect(float X, float Y, float Width, float Height)
{
    public float Left => X;

    public float Top => Y;

    public float Right => X + Width;

    public float Bottom => Y + Height;
}
