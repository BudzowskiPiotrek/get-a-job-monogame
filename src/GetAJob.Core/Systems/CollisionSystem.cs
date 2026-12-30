using GetAJob.Core.Domain;

namespace GetAJob.Core.Systems;

public static class CollisionSystem
{
    public static Vec2 ClampPosition(
        Vec2 desiredPosition,
        float playerWidth,
        float playerHeight,
        float roomWidth,
        float roomHeight)
    {
        var maxX = MathF.Max(0f, roomWidth - playerWidth);
        var maxY = MathF.Max(0f, roomHeight - playerHeight);

        return new Vec2(
            Math.Clamp(desiredPosition.X, 0f, maxX),
            Math.Clamp(desiredPosition.Y, 0f, maxY));
    }
}
