using Game.Gameplay.Board;
using Game.Gameplay.Tiles;

namespace Game.Gameplay.Matching;

public sealed class MatchFinder
{
    private const int MinMatchLength = 3;

    public IReadOnlyList<Match> FindMatches(Board.Board board)
    {
        var matches = new List<Match>();

        FindMatches(
            board,
            MatchDirection.Horizontal,
            matches);

        FindMatches(
            board,
            MatchDirection.Vertical,
            matches);

        return matches;
    }

    private static void FindMatches(
        Board.Board board,
        MatchDirection direction,
        List<Match> matches)
    {
        bool horizontal =
            direction == MatchDirection.Horizontal;

        int lineCount = horizontal
            ? board.Height
            : board.Width;

        int lineLength = horizontal
            ? board.Width
            : board.Height;

        for (int line = 0; line < lineCount; line++)
        {
            TileType? currentType = null;
            int start = 0;
            int length = 0;

            for (int index = 0; index < lineLength; index++)
            {
                BoardPosition position =
                    GetPosition(line, index, direction);

                Tile? tile = board.GetTile(position);

                if (tile != null && tile.Type == currentType)
                {
                    length++;
                    continue;
                }

                if (currentType.HasValue &&
                    length >= MinMatchLength)
                {
                    AddMatch(
                        matches,
                        currentType.Value,
                        direction,
                        line,
                        start,
                        length);
                }

                currentType = tile?.Type;
                start = index;
                length = tile != null ? 1 : 0;
            }

            if (currentType.HasValue &&
                length >= MinMatchLength)
            {
                AddMatch(
                    matches,
                    currentType.Value,
                    direction,
                    line,
                    start,
                    length);
            }
        }
    }

    private static void AddMatch(
        List<Match> matches,
        TileType type,
        MatchDirection direction,
        int line,
        int start,
        int length)
    {
        var positions = new BoardPosition[length];

        for (int i = 0; i < length; i++)
        {
            positions[i] =
                GetPosition(line, start + i, direction);
        }

        matches.Add(
            new Match(type, direction, positions));
    }

    private static BoardPosition GetPosition(
        int line,
        int index,
        MatchDirection direction)
    {
        return direction == MatchDirection.Horizontal
            ? new BoardPosition(index, line)
            : new BoardPosition(line, index);
    }
}