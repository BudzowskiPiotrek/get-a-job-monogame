using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Objects;

namespace GetAJob.Core.Systems;

public static class InteractionSystem
{
    public static IContainer? FindNearbyContainer(
        IReadOnlyList<IContainer> containers,
        Rect fromBounds,
        float range)
    {
        IContainer? nearest = null;
        var nearestDistance = float.MaxValue;

        foreach (var container in containers)
        {
            var distance = GetDistance(fromBounds, container.Bounds);

            if (distance <= range && distance < nearestDistance)
            {
                nearest = container;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    public static bool IsNear(Rect first, Rect second, float range)
    {
        return GetDistance(first, second) <= range;
    }

    private static float GetDistance(Rect first, Rect second)
    {
        var gapX = MathF.Max(0f, MathF.Max(first.Left - second.Right, second.Left - first.Right));
        var gapY = MathF.Max(0f, MathF.Max(first.Top - second.Bottom, second.Top - first.Bottom));
        return MathF.Sqrt((gapX * gapX) + (gapY * gapY));
    }
}
