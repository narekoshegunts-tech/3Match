using Engine.Scheduling;
using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;
using Game.Presentation.Bonuses;
using Game.Presentation.Tiles;

namespace Game.Sequences.Bonuses;

public sealed class BombSequence
{
    private readonly BonusArea _bonusArea;
    private readonly BoardLayout _layout;
    private readonly ExplosionViewFactory _factory;

    private readonly float _delay;
    private readonly float _explosionDuration;
    private readonly float _explosionSize;

    public BombSequence(
        BonusArea bonusArea,
        BoardLayout layout,
        ExplosionViewFactory factory,
        float delay,
        float explosionDuration,
        float explosionSize)
    {
        _bonusArea = bonusArea;
        _layout = layout;
        _factory = factory;

        _delay = delay;
        _explosionDuration = explosionDuration;
        _explosionSize = explosionSize;
    }

    public async Task ExecuteAsync(
        BoardPosition origin,
        TileType type,
        Func<BoardPosition, Task> onHit)
    {
        await Scheduler.Delay(_delay);

        var positions = _bonusArea.GetBomb(origin);

        var tasks = new List<Task>(
            positions.Count + 1);

        tasks.Add(PlayExplosionAsync(origin, type));

        foreach (var position in positions)
        {
            tasks.Add(onHit(position));
        }

        await Task.WhenAll(tasks);
    }

    private Task PlayExplosionAsync(
        BoardPosition origin,
        TileType type)
    {
        var position = _layout.ToWorld(origin);

        var color = TilePalette.GetColor(type);

        var view = _factory.Create(
            position,
            color);

        var scale = _factory.GetScale(
            _explosionSize);

        return view.PlayAsync(
            scale,
            _explosionDuration);
    }
}