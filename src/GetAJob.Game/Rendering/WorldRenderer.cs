using GetAJob.Core.Domain;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GetAJob.Game.Rendering;

public sealed class WorldRenderer : IDisposable
{
    private const float Scale = 3.2f;
    private const float OriginX = 76.8f;
    private const float OriginY = 112f;
    private const float WallThickness = 6f;
    private const float WallHeight = 26f;
    private const float SouthWallHeight = 5f;
    private const float PlayerHeight = 18f;
    private const float BookshelfHeight = 30f;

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

    public WorldRenderer(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
    {
        _spriteBatch = spriteBatch ?? throw new ArgumentNullException(nameof(spriteBatch));

        _pixelTexture = new Texture2D(graphicsDevice, 1, 1);
        _pixelTexture.SetData([Color.White]);
    }

    public static Color Background => new(34, 44, 56);

    public void Draw(World world)
    {
        var room = world.Room;

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        DrawWallsBehindRoom(room);
        DrawFloor(room);

        if (world.Player.Bounds.Bottom < world.Bookshelf.Bounds.Bottom)
        {
            DrawPlayer(world.Player);
            DrawBookshelf(world.Bookshelf);
        }
        else
        {
            DrawBookshelf(world.Bookshelf);
            DrawPlayer(world.Player);
        }

        DrawSouthWall(room);

        _spriteBatch.End();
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
        var screenX = (int)MathF.Round(OriginX + (x * Scale));
        var screenY = (int)MathF.Round(OriginY + (y * Scale));
        var screenWidth = (int)MathF.Round(width * Scale);
        var screenHeight = (int)MathF.Round(height * Scale);

        _spriteBatch.Draw(
            _pixelTexture,
            new Rectangle(screenX, screenY, screenWidth, screenHeight),
            color);
    }

    private static Vector2 Project(float x, float y, float z)
    {
        return new Vector2(
            OriginX + (x * Scale),
            OriginY + (y * Scale) - (z * Scale));
    }

    public void Dispose()
    {
        _pixelTexture.Dispose();
    }
}
