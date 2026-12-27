namespace Game.Configuration;

public static class GameSettings
{
    public const int BoardWidth = 8;
    public const int BoardHeight = 8;

    public const int PointsPerTile = 10;

    public const float GameDuration = 60f;

    public const int TilePoolCapacity =
        BoardWidth * BoardHeight;
}