using System.Numerics;
using Engine.Animation;
using Engine.Objects;

namespace Game.Presentation.Bonuses;

public sealed class DestroyerView
{
    private readonly GameObject _gameObject;

    public DestroyerView(GameObject gameObject)
    {
        _gameObject = gameObject;
    }

    public Task MoveToAsync(
        Vector2 position,
        float duration)
    {
        return Tween.MoveTo(
            _gameObject.Transform,
            position,
            duration).AsTask();
    }

    public void Destroy()
    {
        _gameObject.Destroy();
    }
}