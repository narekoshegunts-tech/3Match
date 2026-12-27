using System.Numerics;
using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;

namespace Game.Sequences.Board;

public sealed class TileRemovalSequence
{
    private readonly TileRemoval _removal;
    private readonly TilePool _pool;
    private readonly BoardView _view;

    private readonly float _duration;

    public TileRemovalSequence(
        TileRemoval removal,
        TilePool pool,
        BoardView view,
        float duration)
    {
        _removal = removal;
        _pool = pool;
        _view = view;
        _duration = duration;
    }

    public async Task<bool> ExecuteAsync(Tile tile)
    {
        if (!_removal.Remove(tile))
            return false;

        try
        {
            await _view.AnimateScaleAsync(
                tile,
                Vector2.Zero,
                _duration);
        }
        finally
        {
            _view.RemoveTile(tile);
            _pool.Return(tile);
        }

        return true;
    }
}