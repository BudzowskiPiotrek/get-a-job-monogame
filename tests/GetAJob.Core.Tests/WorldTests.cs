using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Objects;
using GetAJob.Core.Domain.World;

namespace GetAJob.Core.Tests;

public class WorldTests
{
    [Fact]
    public void DefaultRoom_MatchesConfiguredSize()
    {
        var world = new World();

        Assert.Equal(GameSettings.RoomTilesX, world.Room.TilesX);
        Assert.Equal(GameSettings.RoomTilesY, world.Room.TilesY);
        Assert.Equal(GameSettings.TileSize, world.Room.TileSize);
        Assert.Equal(world.Room.TilesX * world.Room.TileSize, world.Room.Width);
        Assert.Equal(world.Room.TilesY * world.Room.TileSize, world.Room.Height);
    }

    [Fact]
    public void Player_StartsCenteredInRoom()
    {
        var world = new World();
        var playerSize = world.Player.Size;
        var expectedPosition = new Vec2(
            (world.Room.Width - playerSize) / 2f,
            (world.Room.Height - playerSize) / 2f);

        Assert.Equal(GameSettings.PlayerSize, playerSize);
        Assert.Equal(expectedPosition, world.Player.Position);
        Assert.Equal(
            new Rect(expectedPosition.X, expectedPosition.Y, playerSize, playerSize),
            world.Player.Bounds);
    }

    [Fact]
    public void Update_MovesPlayer()
    {
        var world = new World();
        PlacePlayerInOpenSpace(world);
        var start = world.Player.Position;
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: false);
        var deltaTime = (GameSettings.PlayerSize / 2f) / GameSettings.MoveSpeed;

        world.Update(input, deltaTime);

        Assert.True(world.Player.Position.X > start.X);
        AssertPlayerInsideRoom(world);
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
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(false, true, false, true)]
    public void HoldingMovementAgainstWalls_KeepsPlayerInsideRoom(
        bool left,
        bool right,
        bool up,
        bool down)
    {
        var world = new World();
        var input = new InputSnapshot(left, right, up, down);

        for (var frame = 0; frame < 600; frame++)
        {
            world.Update(input, 1f / 60f);
            AssertPlayerInsideRoom(world);
        }

        AssertPlayerInsideRoom(world);
    }

    [Fact]
    public void LargeUpdate_ClampsPlayerInsideRoom()
    {
        var world = new World();
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: true);

        world.Update(input, 1_000f);

        AssertPlayerInsideRoom(world);
    }

    private static void PlacePlayerInOpenSpace(World world)
    {
        var size = world.Player.Size;
        var maxX = world.Room.Width - size;
        var maxY = world.Room.Height - size;
        var deltaTime = (size / 2f) / GameSettings.MoveSpeed;
        var expectedMove = new Vec2(GameSettings.MoveSpeed * deltaTime, 0f);

        for (var yIndex = 0; yIndex <= 32; yIndex++)
        {
            for (var xIndex = 0; xIndex <= 32; xIndex++)
            {
                var position = new Vec2(
                    maxX * xIndex / 32f,
                    maxY * yIndex / 32f);
                var currentBounds = new Rect(position.X, position.Y, size, size);
                var targetBounds = new Rect(
                    position.X + expectedMove.X,
                    position.Y,
                    size,
                    size);

                if (targetBounds.Right > world.Room.Width
                    || OverlapsAnyContainer(world, currentBounds)
                    || OverlapsAnyContainer(world, targetBounds))
                {
                    continue;
                }

                world.Player.Position = position;
                return;
            }
        }

        throw new InvalidOperationException("No open space found to test movement.");
    }

    private static bool OverlapsAnyContainer(World world, Rect bounds)
    {
        foreach (var container in world.Containers)
        {
            if (Overlaps(bounds, container.Bounds))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Overlaps(Rect first, Rect second)
    {
        return first.Left < second.Right
            && first.Right > second.Left
            && first.Top < second.Bottom
            && first.Bottom > second.Top;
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
