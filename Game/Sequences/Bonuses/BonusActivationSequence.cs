using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;
using Game.Sequences.Board;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Sequences.Bonuses;

public sealed class BonusActivationSequence
{
    private readonly GameBoard _board;
    private readonly TileRemovalSequence _removal;
    private readonly LineSequence _line;
    private readonly BombSequence _bomb;

    public BonusActivationSequence(
        GameBoard board,
        TileRemovalSequence removal,
        LineSequence line,
        BombSequence bomb)
    {
        _board = board;
        _removal = removal;
        _line = line;
        _bomb = bomb;
    }

    public async Task ExecuteAsync(Tile tile)
    {
        var position = tile.Position;
        var type = tile.Type;
        var bonus = tile.Bonus;

        if (!await _removal.ExecuteAsync(tile))
            return;

        switch (bonus)
        {
            case BonusType.None:
                break;

            case BonusType.HorizontalLine:
            case BonusType.VerticalLine:

                await _line.ExecuteAsync(
                    position,
                    type,
                    bonus,
                    HitAsync);

                break;

            case BonusType.Bomb:

                await _bomb.ExecuteAsync(
                    position,
                    type,
                    HitAsync);

                break;
        }
    }

    private Task HitAsync(BoardPosition position)
    {
        var tile = _board.GetTile(position);

        if (tile is null)
            return Task.CompletedTask;

        return ExecuteAsync(tile);
    }
}