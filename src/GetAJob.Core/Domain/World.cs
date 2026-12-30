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
        Bookshelves =
        [
            new Bookshelf(
                new Vec2(150f, 5f),
                GameSettings.BookshelfWidth,
                GameSettings.BookshelfHeight),
            new Bookshelf(
                new Vec2(4f, 179f),
                GameSettings.BookshelfWidth,
                GameSettings.BookshelfHeight),
        ];
        Counter = new Counter(
            new Vec2(120f, 45f),
            GameSettings.CounterWidth,
            GameSettings.CounterHeight);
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
            IsInventoryOpen = !IsInventoryOpen;
        }

        if (input.ToggleContainer)
        {
            if (OpenContainer is not null)
            {
                OpenContainer = null;
            }
            else
            {
                var nearbyContainer = FindNearbyContainer();

                if (nearbyContainer is not null)
                {
                    OpenContainer = nearbyContainer;
                    IsInventoryOpen = true;
                }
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

        if (OpenContainer is not null && !IsPlayerNear(OpenContainer))
        {
            OpenContainer = null;
        }
    }

    private IContainer? FindNearbyContainer()
    {
        IContainer? nearest = null;
        var nearestDistance = float.MaxValue;
        var playerBounds = Player.Bounds;

        foreach (var container in Containers)
        {
            var distance = GetDistance(playerBounds, container.Bounds);

            if (distance <= GameSettings.InteractionRange && distance < nearestDistance)
            {
                nearest = container;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    private bool IsPlayerNear(IContainer container)
    {
        return GetDistance(Player.Bounds, container.Bounds) <= GameSettings.InteractionRange;
    }

    private static float GetDistance(Rect first, Rect second)
    {
        var gapX = MathF.Max(0f, MathF.Max(first.Left - second.Right, second.Left - first.Right));
        var gapY = MathF.Max(0f, MathF.Max(first.Top - second.Bottom, second.Top - first.Bottom));
        return MathF.Sqrt((gapX * gapX) + (gapY * gapY));
    }
}
