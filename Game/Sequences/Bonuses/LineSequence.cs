using System.Numerics;
using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;
using Game.Presentation.Bonuses;
using Game.Presentation.Tiles;

namespace Game.Sequences.Bonuses;

public sealed class LineSequence
{
    private readonly BonusArea _bonusArea;
    private readonly BoardLayout _layout;
    private readonly DestroyerViewFactory _factory;

    private readonly float _secondsPerCell;

    public LineSequence(
        BonusArea bonusArea,
        BoardLayout layout,
        DestroyerViewFactory factory,
        float secondsPerCell)
    {
        _bonusArea = bonusArea;
        _layout = layout;
        _factory = factory;
        _secondsPerCell = secondsPerCell;
    }

    public Task ExecuteAsync(
        BoardPosition origin,
        TileType type,
        BonusType bonus,
        Func<BoardPosition, Task> onHit)
    {
        Vector2 direction = bonus switch
        {
            BonusType.HorizontalLine => Vector2.UnitX,
            BonusType.VerticalLine => Vector2.UnitY,

            _ => throw new ArgumentException(
                "Bonus must be a line.",
                nameof(bonus))
        };

        var negativePositions = _bonusArea.GetLine(
            origin,
            bonus,
            positiveDirection: false);

        var positivePositions = _bonusArea.GetLine(
            origin,
            bonus,
            positiveDirection: true);

        Task negative = FlyAsync(
            origin,
            type,
            -direction,
            negativePositions,
            onHit);

        Task positive = FlyAsync(
            origin,
            type,
            direction,
            positivePositions,
            onHit);

        return Task.WhenAll(negative, positive);
    }

    private async Task FlyAsync(
        BoardPosition origin,
        TileType type,
        Vector2 direction,
        IReadOnlyList<BoardPosition> positions,
        Func<BoardPosition, Task> onHit)
    {
        Vector2 start = _layout.ToWorld(origin);

        DestroyerView destroyer = _factory.Create(
            start,
            direction,
            TilePalette.GetColor(type));

        var hits = new List<Task>(positions.Count);

        try
        {
            Vector2 current = start;

            foreach (BoardPosition position in positions)
            {
                current = _layout.ToWorld(position);

                await destroyer.MoveToAsync(
                    current,
                    _secondsPerCell);

                hits.Add(onHit(position));
            }

            Vector2 edge = current +
                direction * (_layout.CellSize * 0.5f);

            await destroyer.MoveToAsync(
                edge,
                _secondsPerCell * 0.5f);
        }
        finally
        {
            destroyer.Destroy();

            await Task.WhenAll(hits);
        }
    }
}