using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Matching;

public sealed class MatchResolver
{
    public MatchResolution Resolve(
        GameBoard board,
        IReadOnlyList<Match> matches,
        Tile? firstMovedTile = null,
        Tile? secondMovedTile = null)
    {
        var matchedTiles = new HashSet<Tile>();

        var horizontalTiles = new HashSet<Tile>();
        var verticalTiles = new HashSet<Tile>();

        var bonuses = new Dictionary<Tile, BonusType>();

        CollectMatchedTiles(
            board,
            matches,
            matchedTiles,
            horizontalTiles,
            verticalTiles);

        ResolveIntersections(
            horizontalTiles,
            verticalTiles,
            bonuses);

        ResolveLinearMatches(
            board,
            matches,
            bonuses,
            firstMovedTile,
            secondMovedTile);

        return CreateResolution(matchedTiles, bonuses);
    }
    
    private static void CollectMatchedTiles(
        GameBoard board,
        IReadOnlyList<Match> matches,
        HashSet<Tile> matchedTiles,
        HashSet<Tile> horizontalTiles,
        HashSet<Tile> verticalTiles)
    {
        foreach (Match match in matches)
        {
            HashSet<Tile> directionalTiles =
                match.Direction == MatchDirection.Horizontal
                    ? horizontalTiles
                    : verticalTiles;

            foreach (BoardPosition position in match.Positions)
            {
                Tile? tile = board.GetTile(position);

                if (tile == null)
                    continue;

                matchedTiles.Add(tile);
                directionalTiles.Add(tile);
            }
        }
    }

    private static void ResolveIntersections(
        HashSet<Tile> horizontalTiles,
        HashSet<Tile> verticalTiles,
        Dictionary<Tile, BonusType> bonuses)
    {
        foreach (Tile tile in horizontalTiles)
        {
            if (!verticalTiles.Contains(tile))
                continue;

            if (tile.Bonus != BonusType.None)
                continue;

            bonuses[tile] = BonusType.Bomb;
        }
    }

    private static void ResolveLinearMatches(
        GameBoard board,
        IReadOnlyList<Match> matches,
        Dictionary<Tile, BonusType> bonuses,
        Tile? firstMovedTile,
        Tile? secondMovedTile)
    {
        foreach (Match match in matches)
        {
            if (match.Length < 4)
                continue;

            if (ContainsIntersectionBomb(board, match, bonuses))
                continue;

            BonusType bonus = GetBonusType(match);

            Tile? target = FindBonusTarget(
                board,
                match,
                firstMovedTile,
                secondMovedTile);

            if (target == null)
                continue;

            if (bonuses.TryGetValue(target, out BonusType existing))
            {
                if (existing == BonusType.Bomb)
                    continue;
            }

            bonuses[target] = bonus;
        }
    }

    private static bool ContainsIntersectionBomb(
        GameBoard board,
        Match match,
        Dictionary<Tile, BonusType> bonuses)
    {
        foreach (BoardPosition position in match.Positions)
        {
            Tile? tile = board.GetTile(position);

            if (tile != null &&
                bonuses.TryGetValue(tile, out BonusType bonus) &&
                bonus == BonusType.Bomb)
            {
                return true;
            }
        }

        return false;
    }

    private static BonusType GetBonusType(Match match)
    {
        if (match.Length >= 5)
            return BonusType.Bomb;

        return match.Direction == MatchDirection.Horizontal
            ? BonusType.HorizontalLine
            : BonusType.VerticalLine;
    }

    private static Tile? FindBonusTarget(
        GameBoard board,
        Match match,
        Tile? firstMovedTile,
        Tile? secondMovedTile)
    {
        Tile? fallback = null;

        foreach (BoardPosition position in match.Positions)
        {
            Tile? tile = board.GetTile(position);

            if (tile == null || tile.Bonus != BonusType.None)
                continue;

            fallback ??= tile;

            if (ReferenceEquals(tile, firstMovedTile) ||
                ReferenceEquals(tile, secondMovedTile))
            {
                return tile;
            }
        }

        return fallback;
    }

    private static MatchResolution CreateResolution(
        HashSet<Tile> matchedTiles,
        Dictionary<Tile, BonusType> bonuses)
    {
        var tilesToRemove = new List<Tile>(
            matchedTiles.Count);

        var bonusesToCreate = new List<BonusCreation>(
            bonuses.Count);

        foreach (Tile tile in matchedTiles)
        {
            if (bonuses.TryGetValue(tile, out BonusType bonus))
            {
                bonusesToCreate.Add(
                    new BonusCreation(tile, bonus));

                continue;
            }

            tilesToRemove.Add(tile);
        }

        return new MatchResolution(
            tilesToRemove,
            bonusesToCreate);
    }
}