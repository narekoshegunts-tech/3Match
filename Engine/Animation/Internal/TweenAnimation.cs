using Engine.Objects;

namespace Engine.Animation.Internal;

internal sealed class TweenAnimation<T> : TweenHandle
{
    private readonly T _from;
    private readonly T _to;

    private readonly float _duration;

    private readonly Action<T> _setter;

    private readonly Func<T, T, float, T> _interpolate;

    private float _elapsed;

    public TweenAnimation(
        GameObject owner,
        T from,
        T to,
        float duration,
        Action<T> setter,
        Func<T, T, float, T> interpolate)
        : base(owner)
    {
        if (!float.IsFinite(duration) || duration < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration));
        }

        _from = from;
        _to = to;
        _duration = duration;
        _setter = setter;
        _interpolate = interpolate;
    }

    internal override void Tick(float deltaTime)
    {
        if (!IsRunning)
            return;

        if (Owner.IsDestroyed)
        {
            Cancel();
            return;
        }

        _elapsed += deltaTime;

        if (_elapsed >= _duration)
        {
            _setter(_to);
            Complete();
            return;
        }

        var progress = _elapsed / _duration;

        var easedProgress = Easing.Easing.Evaluate(
            EasingMode,
            progress);

        var value = _interpolate(
            _from,
            _to,
            easedProgress);

        _setter(value);
    }
}