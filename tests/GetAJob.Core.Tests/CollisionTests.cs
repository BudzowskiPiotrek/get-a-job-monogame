using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.World;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Tests;

public class CollisionTests
{
    private static readonly float PlayerSize = GameSettings.PlayerSize;
    private static readonly float RoomWidth = new Room(
        GameSettings.RoomTilesX,
        GameSettings.RoomTilesY,
        GameSettings.TileSize).Width;
    private static readonly float RoomHeight = new Room(
        GameSettings.RoomTilesX,
        GameSettings.RoomTilesY,
        GameSettings.TileSize).Height;

    [Fact]
    public void PositionInsideRoom_IsUnchanged()
    {
        var desired = new Vec2(
            (RoomWidth - PlayerSize) / 2f,
            (RoomHeight - PlayerSize) / 2f);

        var resolved = Clamp(desired);

        Assert.Equal(desired, resolved);
    }

    [Fact]
    public void PositionPastEdges_StopsAtEachEdge()
    {
        var maxX = RoomWidth - PlayerSize;
        var maxY = RoomHeight - PlayerSize;
        var insideX = maxX / 2f;
        var insideY = maxY / 2f;

        Assert.Equal(new Vec2(0f, insideY), Clamp(new Vec2(-RoomWidth, insideY)));
        Assert.Equal(new Vec2(maxX, insideY), Clamp(new Vec2(RoomWidth * 2f, insideY)));
        Assert.Equal(new Vec2(insideX, 0f), Clamp(new Vec2(insideX, -RoomHeight)));
        Assert.Equal(new Vec2(insideX, maxY), Clamp(new Vec2(insideX, RoomHeight * 2f)));
    }

    [Fact]
    public void PositionPastCorners_StopsAtCorner()
    {
        var maxX = RoomWidth - PlayerSize;
        var maxY = RoomHeight - PlayerSize;

        Assert.Equal(new Vec2(0f, 0f), Clamp(new Vec2(-RoomWidth, -RoomHeight)));
        Assert.Equal(new Vec2(maxX, maxY), Clamp(new Vec2(RoomWidth * 2f, RoomHeight * 2f)));
        Assert.Equal(new Vec2(0f, maxY), Clamp(new Vec2(-RoomWidth, RoomHeight * 2f)));
        Assert.Equal(new Vec2(maxX, 0f), Clamp(new Vec2(RoomWidth * 2f, -RoomHeight)));
    }

    [Fact]
    public void PositionExactlyOnBoundary_IsValid()
    {
        var maxX = RoomWidth - PlayerSize;
        var maxY = RoomHeight - PlayerSize;
        var topLeft = Vec2.Zero;
        var bottomRight = new Vec2(maxX, maxY);

        Assert.Equal(topLeft, Clamp(topLeft));
        Assert.Equal(bottomRight, Clamp(bottomRight));
    }

    private static Vec2 Clamp(Vec2 desired)
    {
        return CollisionSystem.ClampPosition(desired, PlayerSize, PlayerSize, RoomWidth, RoomHeight);
    }
}
