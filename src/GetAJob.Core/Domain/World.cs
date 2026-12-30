using GetAJob.Core.Abstractions;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Domain;

public sealed class World
{
    public World()
        : this(new Room(GameSettings.RoomTilesX, GameSettings.RoomTilesY, GameSettings.TileSize))
    {
    }

    public World(Room room)
    {
        Room = room ?? throw new ArgumentNullException(nameof(room));
        var startPosition = new Vec2(
            (room.Width - GameSettings.PlayerSize) / 2f,
            (room.Height - GameSettings.PlayerSize) / 2f);
        Player = new Player(startPosition, GameSettings.PlayerSize);
    }

    public Room Room { get; }

    public Player Player { get; }

    public void Update(InputSnapshot input, float deltaTime)
    {
        if (deltaTime <= 0f)
        {
            return;
        }

        var displacement = MovementSystem.GetDisplacement(input, deltaTime);
        var desiredPosition = Player.Position + displacement;
        Player.Position = CollisionSystem.ClampPosition(
            desiredPosition,
            Player.Size,
            Player.Size,
            Room.Width,
            Room.Height);
    }
}
