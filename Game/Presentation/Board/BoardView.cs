using System.Numerics;
using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using Game.Presentation.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Presentation.Board;

public sealed class BoardView
{
    private readonly BoardLayout _layout;
    private readonly TileViewFactory _factory;

    private readonly TileAppearanceProvider
        _appearanceProvider;

    private readonly Dictionary<Tile, TileView> _views =
        new();

    public BoardView(
        BoardLayout layout,
        TileViewFactory factory,
        TileAppearanceProvider appearanceProvider)
    {
        _layout = layout;
        _factory = factory;
        _appearanceProvider = appearanceProvider;
    }

    public void Initialize(GameBoard board)
    {
        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                var position = new BoardPosition(x, y);

                Tile? tile = board.GetTile(position);

                if (tile != null)
                    AddTile(tile);
            }
        }
    }

    public void AddTile(Tile tile)
    {
        AddTile(tile, tile.Position);
    }

    public void AddTile(
        Tile tile,
        BoardPosition initialPosition)
    {
        TileAppearance appearance =
            _appearanceProvider.GetAppearance(tile);

        TileView view = _factory.Create(
            tile,
            appearance);

        view.SetPosition(
            _layout.ToWorld(initialPosition));

        _views.Add(tile, view);
    }

    public void RemoveTile(Tile tile)
    {
        if (_views.Remove(tile, out TileView? view))
        {
            view.Destroy();
        }
    }

    public void UpdateAppearance(Tile tile)
    {
        TileAppearance appearance =
            _appearanceProvider.GetAppearance(tile);

        _views[tile].SetAppearance(appearance);
    }

    public void UpdatePosition(Tile tile)
    {
        _views[tile].SetPosition(
            _layout.ToWorld(tile.Position));
    }
    
    public Task AnimatePositionAsync(
        Tile tile,
        BoardPosition position,
        float duration)
    {
        var view = _views[tile];

        var worldPosition = _layout.ToWorld(position);

        return view.MoveToAsync(worldPosition, duration);
    }

    public Task AnimatePositionAsync(
        Tile tile,
        float duration)
    {
        Vector2 target =
            _layout.ToWorld(tile.Position);

        return _views[tile].MoveToAsync(
            target,
            duration);
    }

    public Task AnimateSwapAsync(
        Tile first,
        Tile second,
        float duration)
    {
        Task firstAnimation =
            AnimatePositionAsync(first, duration);

        Task secondAnimation =
            AnimatePositionAsync(second, duration);

        return Task.WhenAll(
            firstAnimation,
            secondAnimation);
    }
    
    public Task AnimateScaleAsync(
        Tile tile,
        Vector2 scale,
        float duration)
    {
        return _views[tile].AnimateScaleAsync(
            scale,
            duration);
    }

    public Task AnimateRemovalAsync(
        IReadOnlyList<Tile> tiles,
        float duration)
    {
        var animations = new Task[tiles.Count];

        for (int i = 0; i < tiles.Count; i++)
        {
            Tile tile = tiles[i];

            animations[i] =
                _views[tile].AnimateRemovalAsync(duration);
        }

        return Task.WhenAll(animations);
    }
    
    public bool Contains(Tile tile)
    {
        return _views.ContainsKey(tile);
    }

    public void SetSelected(
        Tile tile,
        bool selected)
    {
        _views[tile].SetSelected(selected);
    }

    public void OnSelectionChanged(
        Tile? previous,
        Tile? current)
    {
        if (previous != null)
            SetSelected(previous, false);

        if (current != null)
            SetSelected(current, true);
    }

    public void Clear()
    {
        foreach (TileView view in _views.Values)
        {
            view.Destroy();
        }

        _views.Clear();
    }
}