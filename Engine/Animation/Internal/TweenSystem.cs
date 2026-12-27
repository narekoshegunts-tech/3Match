namespace Engine.Animation.Internal;

internal sealed class TweenSystem
{
    private readonly List<TweenHandle> _active = new();
    private readonly List<TweenHandle> _pending = new();

    private bool _isUpdating;
    private bool _isShutdown;

    public TweenHandle Add(TweenHandle tween)
    {
        ArgumentNullException.ThrowIfNull(tween);

        if (_isShutdown)
        {
            throw new InvalidOperationException(
                "Tween system is shut down.");
        }

        if (tween.Owner.IsDestroyed)
        {
            throw new InvalidOperationException(
                "Tween owner is destroyed.");
        }

        if (_isUpdating)
            _pending.Add(tween);
        else
            _active.Add(tween);

        return tween;
    }

    public void Tick(float deltaTime)
    {
        if (_isShutdown)
            return;

        if (_isUpdating)
        {
            throw new InvalidOperationException(
                "Tween system is already updating.");
        }

        if (!float.IsFinite(deltaTime) || deltaTime < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaTime));
        }

        _isUpdating = true;

        var writeIndex = 0;
        var readIndex = 0;

        try
        {
            for (; readIndex < _active.Count; readIndex++)
            {
                var tween = _active[readIndex];

                if (!tween.IsRunning)
                    continue;

                try
                {
                    tween.Tick(deltaTime);
                }
                catch (Exception exception)
                {
                    tween.Fail(exception);
                    throw;
                }

                if (tween.IsRunning)
                {
                    _active[writeIndex++] = tween;
                }
            }
        }
        finally
        {
            for (; readIndex < _active.Count; readIndex++)
            {
                var tween = _active[readIndex];

                if (tween.IsRunning)
                    _active[writeIndex++] = tween;
            }

            _active.RemoveRange(
                writeIndex,
                _active.Count - writeIndex);

            _active.AddRange(_pending);
            _pending.Clear();

            _isUpdating = false;
        }
    }

    public void Shutdown()
    {
        if (_isShutdown)
            return;

        if (_isUpdating)
        {
            throw new InvalidOperationException(
                "Cannot shut down during tween update.");
        }

        _isShutdown = true;

        CancelAll(_active);
        CancelAll(_pending);
    }

    private static void CancelAll(
        List<TweenHandle> tweens)
    {
        for (var i = 0; i < tweens.Count; i++)
        {
            tweens[i].Cancel();
        }

        tweens.Clear();
    }
}