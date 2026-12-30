using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;

namespace GetAJob.Core.Systems;

public static class MovementSystem
{
    public static Vec2 GetDisplacement(InputSnapshot input, float deltaTime)
    {
        if (deltaTime <= 0f)
        {
            return Vec2.Zero;
        }

        var horizontal = (input.Right ? 1f : 0f) - (input.Left ? 1f : 0f);
        var vertical = (input.Down ? 1f : 0f) - (input.Up ? 1f : 0f);
        var direction = new Vec2(horizontal, vertical).Normalized();

        return direction * (GameSettings.MoveSpeed * deltaTime);
    }
}
