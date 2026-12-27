using Game.Gameplay.Board;
using Game.Gameplay.Matching;
using Game.Gameplay.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Interaction;

public sealed class TileSwap
{
    private readonly GameBoard _board;
    private readonly MatchFinder _matchFinder;

    public TileSwap(
        GameBoard board,
        MatchFinder matchFinder)
    {
        _board = board;
        _matchFinder = matchFinder;
    }

    public bool CanSwap(Tile first, Tile second)
    {
        if (!_board.Contains(first.Position) ||
            !_board.Contains(second.Position))
        {
            return false;
        }

        if (!first.Position.IsAdjacentTo(second.Position))
            return false;

        return ReferenceEquals(
                   _board.GetTile(first.Position), first) &&
               ReferenceEquals(
                   _board.GetTile(second.Position), second);
    }

    public void Swap(Tile first, Tile second)
    {
        if (!CanSwap(first, second))
        {
            throw new InvalidOperationException(
                "Cannot swap these tiles.");
        }

        _board.Swap(first.Position, second.Position);
    }

    public IReadOnlyList<Match> FindCreatedMatches(
        Tile first,
        Tile second)
    {
        if (first.Type == second.Type)
            return Array.Empty<Match>();

        IReadOnlyList<Match> matches =
            _matchFinder.FindMatches(_board);

        var createdMatches = new List<Match>();

        foreach (Match match in matches)
        {
            foreach (BoardPosition position in match.Positions)
            {
                if (position != first.Position &&
                    position != second.Position)
                {
                    continue;
                }

                createdMatches.Add(match);
                break;
            }
        }

        return createdMatches;
    }
}