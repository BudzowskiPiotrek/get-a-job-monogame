namespace GetAJob.Core.Domain.World;

public sealed class Room
{
    public Room(int tilesX, int tilesY, float tileSize)
    {
        if (tilesX <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tilesX), "Room width must be positive.");
        }

        if (tilesY <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tilesY), "Room height must be positive.");
        }

        if (tileSize <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(tileSize), "Tile size must be positive.");
        }

        TilesX = tilesX;
        TilesY = tilesY;
        TileSize = tileSize;
    }

    public int TilesX { get; }

    public int TilesY { get; }

    public float TileSize { get; }

    public float Width => TilesX * TileSize;

    public float Height => TilesY * TileSize;
}
