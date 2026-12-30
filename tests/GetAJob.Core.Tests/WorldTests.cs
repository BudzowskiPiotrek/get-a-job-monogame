using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain;

namespace GetAJob.Core.Tests;

public class WorldTests
{
    [Fact]
    public void DefaultRoom_IsThreeByThreeTilesOf192Units()
    {
        var world = new World();

        Assert.Equal(3, world.Room.TilesX);
        Assert.Equal(3, world.Room.TilesY);
        Assert.Equal(64f, world.Room.TileSize);
        Assert.Equal(192f, world.Room.Width);
        Assert.Equal(192f, world.Room.Height);
    }

    [Fact]
    public void Player_StartsCenteredInRoom()
    {
        var world = new World();

        Assert.Equal(new Vec2(80f, 80f), world.Player.Position);
        Assert.Equal(32f, world.Player.Size);
        Assert.Equal(new Rect(80f, 80f, 32f, 32f), world.Player.Bounds);
    }

    [Fact]
    public void Update_MovesPlayer()
    {
        var world = new World();
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: false);

        world.Update(input, 0.25f);

        Assert.Equal(new Vec2(104f, 80f), world.Player.Position);
    }

    [Fact]
    public void Update_WithNonPositiveDeltaTime_DoesNotMovePlayer()
    {
        var world = new World();
        var start = world.Player.Position;
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: true);

        world.Update(input, 0f);
        world.Update(input, -0.25f);

        Assert.Equal(start, world.Player.Position);
    }

    [Theory]
    [InlineData(true, false, false, false, 0f, 80f)]
    [InlineData(false, true, false, false, 160f, 80f)]
    [InlineData(false, false, true, false, 80f, 0f)]
    [InlineData(false, false, false, true, 80f, 160f)]
    [InlineData(true, false, true, false, 0f, 0f)]
    [InlineData(false, true, false, true, 160f, 160f)]
    public void HoldingMovementAgainstWalls_KeepsPlayerInsideRoom(
        bool left,
        bool right,
        bool up,
        bool down,
        float expectedX,
        float expectedY)
    {
        var world = new World();
        var input = new InputSnapshot(left, right, up, down);

        for (var frame = 0; frame < 600; frame++)
        {
            world.Update(input, 1f / 60f);
            AssertPlayerInsideRoom(world);
        }

        Assert.Equal(new Vec2(expectedX, expectedY), world.Player.Position);
    }

    [Fact]
    public void LargeUpdate_ClampsPlayerInsideRoom()
    {
        var world = new World();
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: true);

        world.Update(input, 1_000f);

        Assert.Equal(new Vec2(160f, 160f), world.Player.Position);
        AssertPlayerInsideRoom(world);
    }

    private static void AssertPlayerInsideRoom(World world)
    {
        var bounds = world.Player.Bounds;

        Assert.InRange(bounds.Left, 0f, world.Room.Width);
        Assert.InRange(bounds.Top, 0f, world.Room.Height);
        Assert.InRange(bounds.Right, 0f, world.Room.Width);
        Assert.InRange(bounds.Bottom, 0f, world.Room.Height);
    }
}
