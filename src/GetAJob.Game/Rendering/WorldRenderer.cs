using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Items;
using GetAJob.Core.Domain.Objects;
using GetAJob.Core.Domain.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GetAJob.Game.Rendering;

public sealed class WorldRenderer : IDisposable
{
    private const float Scale = 3.2f;
    private const float WallThickness = 6f;
    private const float WallHeight = 26f;
    private const float SouthWallHeight = 5f;
    private const float PlayerHeight = 18f;
    private const float BookshelfHeight = 30f;
    private const float CounterHeight = 20f;
    private const int InventorySlotSize = 56;
    private const int InventorySlotGap = 8;
    private const int InventoryPadding = 12;

    private static readonly Color LightTile = new(64, 82, 100);
    private static readonly Color DarkTile = new(54, 70, 86);
    private static readonly Color WallTop = new(92, 106, 122);
    private static readonly Color WallFront = new(72, 86, 102);
    private static readonly Color WallSideTop = new(82, 96, 112);
    private static readonly Color WallSideFront = new(62, 76, 92);
    private static readonly Color PlayerTopColor = new(255, 204, 92);
    private static readonly Color PlayerFrontColor = new(224, 148, 48);
    private static readonly Color PlayerBeltColor = new(148, 88, 36);
    private static readonly Color BookshelfTopColor = new(132, 88, 54);
    private static readonly Color BookshelfFrontColor = new(100, 64, 40);
    private static readonly Color ShelfColor = new(62, 38, 24);
    private static readonly Color CounterTopColor = new(176, 138, 92);
    private static readonly Color CounterFrontColor = new(124, 88, 58);
    private static readonly Color CounterTrimColor = new(86, 58, 38);
    private static readonly Color InventoryPanelColor = new(18, 24, 32, 235);
    private static readonly Color InventoryBorderColor = new(180, 140, 80);
    private static readonly Color ContainerInventoryBorderColor = new(96, 156, 204);
    private static readonly Color InventorySlotBorderColor = new(86, 98, 114);
    private static readonly Color InventorySlotColor = new(42, 52, 66);
    private static readonly Color ItemIconColor = new(228, 170, 72);
    private static readonly Color ItemIconHighlightColor = new(255, 220, 140);
    private static readonly Color[] BookColors =
    [
        new(196, 64, 64),
        new(64, 148, 96),
        new(64, 108, 184),
        new(200, 156, 64),
        new(148, 84, 164),
        new(64, 152, 168),
    ];

    private readonly SpriteBatch _spriteBatch;
    private readonly Texture2D _pixelTexture;
    private readonly List<RenderItem> _renderItems = [];
    private readonly int _viewportWidth;
    private readonly int _viewportHeight;
    private float _originX;
    private float _originY;

    public WorldRenderer(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
    {
        _spriteBatch = spriteBatch ?? throw new ArgumentNullException(nameof(spriteBatch));
        _viewportWidth = graphicsDevice.Viewport.Width;
        _viewportHeight = graphicsDevice.Viewport.Height;

        _pixelTexture = new Texture2D(graphicsDevice, 1, 1);
        _pixelTexture.SetData([Color.White]);
    }

    public static Color Background => new(34, 44, 56);

    public void Draw(World world)
    {
        var room = world.Room;
        UpdateCamera(world.Player);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        DrawWallsBehindRoom(room);
        DrawFloor(room);

        _renderItems.Clear();
        _renderItems.Add(new RenderItem(world.Player.Bounds.Bottom, RenderKind.Player, 0));
        _renderItems.Add(new RenderItem(world.Counter.Bounds.Bottom, RenderKind.Counter, 0));

        for (var i = 0; i < world.Bookshelves.Count; i++)
        {
            _renderItems.Add(new RenderItem(
                world.Bookshelves[i].Bounds.Bottom,
                RenderKind.Bookshelf,
                i));
        }

        _renderItems.Sort(static (left, right) => left.Bottom.CompareTo(right.Bottom));

        foreach (var item in _renderItems)
        {
            switch (item.Kind)
            {
                case RenderKind.Player:
                    DrawPlayer(world.Player);
                    break;
                case RenderKind.Counter:
                    DrawCounter(world.Counter);
                    break;
                case RenderKind.Bookshelf:
                    DrawBookshelf(world.Bookshelves[item.Index]);
                    break;
            }
        }

        DrawSouthWall(room);

        if (world.IsInventoryOpen)
        {
            DrawInventoryOverlay(world.Player.Inventory, InventoryBorderColor, InventorySide.Left);
        }

        if (world.OpenContainer is not null)
        {
            DrawInventoryOverlay(world.OpenContainer.Inventory, ContainerInventoryBorderColor, InventorySide.Right);
        }

        _spriteBatch.End();
    }

    private void DrawInventoryOverlay(Inventory inventory, Color borderColor, InventorySide side)
    {
        var gridWidth = (inventory.Columns * InventorySlotSize)
            + ((inventory.Columns - 1) * InventorySlotGap);
        var gridHeight = (inventory.Rows * InventorySlotSize)
            + ((inventory.Rows - 1) * InventorySlotGap);
        var panelWidth = gridWidth + (InventoryPadding * 2);
        var panelHeight = gridHeight + (InventoryPadding * 2);
        var centerX = side == InventorySide.Left
            ? _viewportWidth / 3
            : (_viewportWidth * 2) / 3;
        var panelX = centerX - (panelWidth / 2);
        var panelY = (_viewportHeight - panelHeight) / 2;
        var border = 4;

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(panelX - border, panelY - border, panelWidth + (border * 2), panelHeight + (border * 2)),
            borderColor);
        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(panelX, panelY, panelWidth, panelHeight),
            InventoryPanelColor);

        for (var row = 0; row < inventory.Rows; row++)
        {
            for (var column = 0; column < inventory.Columns; column++)
            {
                var slotX = panelX + InventoryPadding + (column * (InventorySlotSize + InventorySlotGap));
                var slotY = panelY + InventoryPadding + (row * (InventorySlotSize + InventorySlotGap));

                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(slotX, slotY, InventorySlotSize, InventorySlotSize),
                    InventorySlotBorderColor);
                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(slotX + 2, slotY + 2, InventorySlotSize - 4, InventorySlotSize - 4),
                    InventorySlotColor);

                var item = inventory.GetSlot((row * inventory.Columns) + column);

                if (item is null)
                {
                    continue;
                }

                var iconSize = InventorySlotSize - 24;
                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(slotX + 12, slotY + 12, iconSize, iconSize),
                    ItemIconColor);
                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(slotX + 16, slotY + 16, 10, 10),
                    ItemIconHighlightColor);
            }
        }
    }

    private void UpdateCamera(Player player)
    {
        var playerCenterX = player.Position.X + (player.Size / 2f);
        var playerVisualCenterY = player.Position.Y + ((player.Size - PlayerHeight) / 2f);

        _originX = (_viewportWidth / 2f) - (playerCenterX * Scale);
        _originY = (_viewportHeight / 2f) - (playerVisualCenterY * Scale);
    }

    private void DrawFloor(Room room)
    {
        for (var y = 0; y < room.TilesY; y++)
        {
            for (var x = 0; x < room.TilesX; x++)
            {
                var color = (x + y) % 2 == 0 ? LightTile : DarkTile;
                DrawScreenRect(
                    x * room.TileSize,
                    y * room.TileSize,
                    room.TileSize,
                    room.TileSize,
                    color);
            }
        }
    }

    private void DrawWallsBehindRoom(Room room)
    {
        var thickness = WallThickness;
        var width = room.Width;
        var height = room.Height;

        DrawObliqueBox(
            new Rect(-thickness, -thickness, width + (thickness * 2f), thickness),
            WallHeight,
            WallTop,
            WallFront);

        DrawObliqueBox(
            new Rect(-thickness, 0f, thickness, height),
            WallHeight,
            WallSideTop,
            WallSideFront);

        DrawObliqueBox(
            new Rect(width, 0f, thickness, height),
            WallHeight,
            WallSideTop,
            WallSideFront);
    }

    private void DrawSouthWall(Room room)
    {
        var thickness = WallThickness;
        DrawObliqueBox(
            new Rect(-thickness, room.Height, room.Width + (thickness * 2f), thickness),
            SouthWallHeight,
            WallTop,
            WallFront);
    }

    private void DrawPlayer(Player player)
    {
        var bounds = player.Bounds;
        DrawObliqueBox(bounds, PlayerHeight, PlayerTopColor, PlayerFrontColor);

        var top = Project(bounds.X, bounds.Y, PlayerHeight);
        var frontTop = top.Y + (bounds.Height * Scale);
        var frontHeight = PlayerHeight * Scale;
        var x = (int)MathF.Round(top.X);
        var width = (int)MathF.Round(bounds.Width * Scale);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(
                x,
                (int)MathF.Round(frontTop + (frontHeight * 0.68f)),
                width,
                Math.Max(2, (int)MathF.Round(frontHeight * 0.14f))),
            PlayerBeltColor);
    }

    private void DrawBookshelf(Bookshelf bookshelf)
    {
        var bounds = bookshelf.Bounds;
        DrawObliqueBox(bounds, BookshelfHeight, BookshelfTopColor, BookshelfFrontColor);

        var top = Project(bounds.X, bounds.Y, BookshelfHeight);
        var x = (int)MathF.Round(top.X);
        var frontTop = (int)MathF.Round(top.Y + (bounds.Height * Scale));
        var width = (int)MathF.Round(bounds.Width * Scale);
        var frontHeight = (int)MathF.Round(BookshelfHeight * Scale);
        var frame = Math.Max(2, width / 16);
        var shelfThickness = Math.Max(2, frame / 2);
        var shelfCount = 3;
        var innerX = x + frame;
        var innerWidth = width - (frame * 2);
        var innerTop = frontTop + frame;
        var innerHeight = frontHeight - (frame * 2);
        var rowHeight = (innerHeight - (shelfThickness * (shelfCount - 1))) / shelfCount;

        for (var row = 0; row < shelfCount; row++)
        {
            var rowTop = innerTop + (row * (rowHeight + shelfThickness));
            var shelfY = rowTop + rowHeight;
            var bookX = innerX;
            var bookRight = innerX + innerWidth;
            var bookIndex = row * 4;

            while (bookX + 4 <= bookRight)
            {
                var bookWidth = Math.Min(6 + ((bookIndex % 3) * 2), bookRight - bookX);
                var bookHeight = rowHeight - 2 - ((bookIndex % 3) * 2);
                var color = BookColors[(bookIndex + row) % BookColors.Length];
                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(bookX, shelfY - bookHeight, bookWidth, bookHeight),
                    color);
                bookX += bookWidth + 2;
                bookIndex++;
            }

            _spriteBatch.Draw(
                _pixelTexture,
                new Rectangle(x, shelfY, width, shelfThickness),
                ShelfColor);
        }
    }

    private void DrawCounter(Counter counter)
    {
        var bounds = counter.Bounds;
        DrawObliqueBox(bounds, CounterHeight, CounterTopColor, CounterFrontColor);

        var top = Project(bounds.X, bounds.Y, CounterHeight);
        var x = (int)MathF.Round(top.X);
        var width = (int)MathF.Round(bounds.Width * Scale);
        var frontTop = (int)MathF.Round(top.Y + (bounds.Height * Scale));
        var frontHeight = (int)MathF.Round(CounterHeight * Scale);
        var trim = Math.Max(2, width / 24);
        var kickboardHeight = Math.Max(2, (int)MathF.Round(frontHeight * 0.18f));
        var drawerCount = 2;
        var innerX = x + trim;
        var innerWidth = width - (trim * 2);
        var drawerWidth = innerWidth / drawerCount;
        var handleWidth = Math.Max(4, drawerWidth / 5);
        var handleHeight = Math.Max(2, trim / 2);
        var handleY = frontTop + ((frontHeight - kickboardHeight) / 2);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(x, frontTop, width, trim),
            CounterTrimColor);
        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(x, frontTop + frontHeight - kickboardHeight, width, kickboardHeight),
            CounterTrimColor);

        for (var i = 0; i < drawerCount; i++)
        {
            var drawerX = innerX + (i * drawerWidth);
            var handleX = drawerX + ((drawerWidth - handleWidth) / 2);

            _spriteBatch.Draw(
                _pixelTexture,
                new Rectangle(handleX, handleY, handleWidth, handleHeight),
                CounterTrimColor);

            if (i > 0)
            {
                _spriteBatch.Draw(
                    _pixelTexture,
                    new Rectangle(drawerX, frontTop + trim, Math.Max(1, trim / 2), frontHeight - trim - kickboardHeight),
                    CounterTrimColor);
            }
        }
    }

    private void DrawObliqueBox(Rect footprint, float height, Color topColor, Color frontColor)
    {
        var top = Project(footprint.X, footprint.Y, height);
        var topX = (int)MathF.Round(top.X);
        var topY = (int)MathF.Round(top.Y);
        var width = (int)MathF.Round(footprint.Width * Scale);
        var depth = (int)MathF.Round(footprint.Height * Scale);
        var frontHeight = (int)MathF.Round(height * Scale);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(topX, topY, width, depth),
            topColor);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(topX, topY + depth, width, frontHeight),
            frontColor);
    }

    private void DrawScreenRect(float x, float y, float width, float height, Color color)
    {
        var screenX = (int)MathF.Round(_originX + (x * Scale));
        var screenY = (int)MathF.Round(_originY + (y * Scale));
        var screenWidth = (int)MathF.Round(width * Scale);
        var screenHeight = (int)MathF.Round(height * Scale);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(screenX, screenY, screenWidth, screenHeight),
            color);
    }

    private Vector2 Project(float x, float y, float z)
    {
        return new Vector2(
            _originX + (x * Scale),
            _originY + (y * Scale) - (z * Scale));
    }

    public void Dispose()
    {
        _pixelTexture.Dispose();
    }

    private enum RenderKind
    {
        Player,
        Counter,
        Bookshelf,
    }

    private enum InventorySide
    {
        Left,
        Right,
    }

    private readonly record struct RenderItem(float Bottom, RenderKind Kind, int Index);
}
