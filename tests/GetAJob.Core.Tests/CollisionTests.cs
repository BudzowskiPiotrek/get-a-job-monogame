using GetAJob.Core.Domain.Common;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Tests;

public class CollisionTests
{
    private const float PlayerSize = 32f;
    private const float RoomWidth = 192f;
    private const float RoomHeight = 192f;

    [Fact]
    public void PositionInsideRoom_IsUnchanged()
    {
        var desired = new Vec2(80f, 96f);

        var resolved = Clamp(desired);

        Assert.Equal(desired, resolved);
    }

    [Theory]
    [InlineData(-10f, 80f, 0f, 80f)]
    [InlineData(250f, 80f, 160f, 80f)]
    [InlineData(80f, -10f, 80f, 0f)]
    [InlineData(80f, 250f, 80f, 160f)]
    public void PositionPastEdge_StopsAtThatEdge(
        float desiredX,
        float desiredY,
        float expectedX,
        float expectedY)
    {
        var resolved = Clamp(new Vec2(desiredX, desiredY));

        Assert.Equal(new Vec2(expectedX, expectedY), resolved);
    }

    [Theory]
    [InlineData(-10f, -10f, 0f, 0f)]
    [InlineData(250f, 250f, 160f, 160f)]
    [InlineData(-10f, 250f, 0f, 160f)]
    [InlineData(250f, -10f, 160f, 0f)]
    public void PositionPastCorner_StopsAtCorner(
        float desiredX,
        float desiredY,
        float expectedX,
        float expectedY)
    {
        var resolved = Clamp(new Vec2(desiredX, desiredY));

        Assert.Equal(new Vec2(expectedX, expectedY), resolved);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(160f, 160f)]
    public void PositionExactlyOnBoundary_IsValid(float x, float y)
    {
        var desired = new Vec2(x, y);

        var resolved = Clamp(desired);

        Assert.Equal(desired, resolved);
    }

    private static Vec2 Clamp(Vec2 desired)
    {
        return CollisionSystem.ClampPosition(desired, PlayerSize, PlayerSize, RoomWidth, RoomHeight);
    }
}
