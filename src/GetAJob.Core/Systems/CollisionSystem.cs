using GetAJob.Core.Domain.Common;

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

    public static Vec2 ResolveObstacle(
        Vec2 currentPosition,
        Vec2 desiredPosition,
        float playerWidth,
        float playerHeight,
        Rect obstacle)
    {
        var resolvedX = desiredPosition.X;

        if (Overlaps(resolvedX, currentPosition.Y, playerWidth, playerHeight, obstacle))
        {
            if (desiredPosition.X > currentPosition.X)
            {
                resolvedX = MathF.Min(resolvedX, obstacle.Left - playerWidth);
            }
            else if (desiredPosition.X < currentPosition.X)
            {
                resolvedX = MathF.Max(resolvedX, obstacle.Right);
            }
            else
            {
                resolvedX = currentPosition.X;
            }
        }

        var resolvedY = desiredPosition.Y;

        if (Overlaps(resolvedX, resolvedY, playerWidth, playerHeight, obstacle))
        {
            if (desiredPosition.Y > currentPosition.Y)
            {
                resolvedY = MathF.Min(resolvedY, obstacle.Top - playerHeight);
            }
            else if (desiredPosition.Y < currentPosition.Y)
            {
                resolvedY = MathF.Max(resolvedY, obstacle.Bottom);
            }
            else
            {
                resolvedY = currentPosition.Y;
            }
        }

        return new Vec2(resolvedX, resolvedY);
    }

    private static bool Overlaps(
        float x,
        float y,
        float width,
        float height,
        Rect obstacle)
    {
        return x < obstacle.Right
            && x + width > obstacle.Left
            && y < obstacle.Bottom
            && y + height > obstacle.Top;
    }
}
