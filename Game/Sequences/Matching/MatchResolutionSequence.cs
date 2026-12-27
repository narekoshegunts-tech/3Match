using System.Numerics;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Matching;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;
using Game.Sequences.Bonuses;

namespace Game.Sequences.Matching;

public sealed class MatchResolutionSequence
{
    private readonly BonusActivationSequence _activation;
    private readonly BoardView _view;

    private readonly float _removalDuration;
    private readonly float _appearanceDuration;

    public MatchResolutionSequence(
        BonusActivationSequence activation,
        BoardView view,
        float removalDuration,
        float appearanceDuration)
    {
        _activation = activation;
        _view = view;

        _removalDuration = removalDuration;
        _appearanceDuration = appearanceDuration;
    }

    public async Task ExecuteAsync(
        MatchResolution resolution)
    {
        if (!resolution.HasChanges)
            return;

        var animations = new List<Task>(
            resolution.TilesToRemove.Count +
            resolution.BonusesToCreate.Count);

        foreach (BonusCreation creation
                 in resolution.BonusesToCreate)
        {
            animations.Add(
                _view.AnimateScaleAsync(
                    creation.Tile,
                    Vector2.Zero,
                    _removalDuration));
        }

        foreach (Tile tile in resolution.TilesToRemove)
        {
            animations.Add(
                _activation.ExecuteAsync(tile));
        }

        await Task.WhenAll(animations);

        await CreateBonusesAsync(
            resolution.BonusesToCreate);
    }

    private Task CreateBonusesAsync(
        IReadOnlyList<BonusCreation> bonuses)
    {
        var animations = new List<Task>(bonuses.Count);

        foreach (BonusCreation creation in bonuses)
        {
            Tile tile = creation.Tile;

            if (!_view.Contains(tile))
                continue;

            tile.SetBonus(creation.Bonus);

            _view.UpdateAppearance(tile);

            animations.Add(
                _view.AnimateScaleAsync(
                    tile,
                    Vector2.One,
                    _appearanceDuration));
        }

        return Task.WhenAll(animations);
    }
}