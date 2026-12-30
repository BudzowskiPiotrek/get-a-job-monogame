using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Objects;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Domain.World;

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
        Bookshelves = DefaultWorldLayout.CreateBookshelves();
        Counter = DefaultWorldLayout.CreateCounter();
        Containers = [.. Bookshelves, Counter];
    }

    public Room Room { get; }

    public Player Player { get; }

    public IReadOnlyList<Bookshelf> Bookshelves { get; }

    public Counter Counter { get; }

    public IReadOnlyList<IContainer> Containers { get; }

    public bool IsInventoryOpen { get; private set; }

    public IContainer? OpenContainer { get; private set; }

    public void Update(InputSnapshot input, float deltaTime)
    {
        if (input.ToggleInventory)
        {
            if (IsInventoryOpen || OpenContainer is not null)
            {
                IsInventoryOpen = false;
                OpenContainer = null;
            }
            else
            {
                IsInventoryOpen = true;
                OpenContainer = InteractionSystem.FindNearbyContainer(
                    Containers,
                    Player.Bounds,
                    GameSettings.InteractionRange);
            }
        }

        if (deltaTime <= 0f)
        {
            return;
        }

        var displacement = MovementSystem.GetDisplacement(input, deltaTime);
        var desiredPosition = Player.Position + displacement;
        var clampedPosition = CollisionSystem.ClampPosition(
            desiredPosition,
            Player.Size,
            Player.Size,
            Room.Width,
            Room.Height);
        var resolvedPosition = clampedPosition;

        foreach (var bookshelf in Bookshelves)
        {
            resolvedPosition = CollisionSystem.ResolveObstacle(
                Player.Position,
                resolvedPosition,
                Player.Size,
                Player.Size,
                bookshelf.Bounds);
        }

        Player.Position = CollisionSystem.ResolveObstacle(
            Player.Position,
            resolvedPosition,
            Player.Size,
            Player.Size,
            Counter.Bounds);

        if (OpenContainer is not null
            && !InteractionSystem.IsNear(Player.Bounds, OpenContainer.Bounds, GameSettings.InteractionRange))
        {
            OpenContainer = null;
        }
    }
}
