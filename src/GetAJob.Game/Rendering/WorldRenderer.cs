using GetAJob.Core.Domain;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GetAJob.Game.Rendering;

public sealed class WorldRenderer : IDisposable
{
    private const float Scale = 4f;

    private static readonly Color LightTile = new(64, 82, 100);
    private static readonly Color DarkTile = new(54, 70, 86);
    private static readonly Color PlayerColor = new(240, 176, 64);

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
        var tileSize = (int)(room.TileSize * Scale);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        for (var y = 0; y < room.TilesY; y++)
        {
            for (var x = 0; x < room.TilesX; x++)
            {
                var color = (x + y) % 2 == 0 ? LightTile : DarkTile;
                var destination = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);
                _spriteBatch.Draw(_pixelTexture, destination, color);
            }
        }

        var bounds = world.Player.Bounds;
        var playerDestination = new Rectangle(
            (int)(bounds.X * Scale),
            (int)(bounds.Y * Scale),
            (int)(bounds.Width * Scale),
            (int)(bounds.Height * Scale));
        _spriteBatch.Draw(_pixelTexture, playerDestination, PlayerColor);

        _spriteBatch.End();
    }

    public void Dispose()
    {
        _pixelTexture.Dispose();
    }
}
