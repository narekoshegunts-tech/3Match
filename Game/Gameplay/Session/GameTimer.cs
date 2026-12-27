namespace Game.Gameplay.Session;

public sealed class GameTimer
{
    public float Duration { get; }

    public float RemainingTime { get; private set; }

    public int RemainingSeconds =>
        (int)MathF.Ceiling(RemainingTime);

    public float Progress =>
        RemainingTime / Duration;

    public bool IsFinished =>
        RemainingTime <= 0f;

    public event Action<int>? TimeChanged;

    public event Action<float>? ProgressChanged;

    public event Action? Finished;

    public GameTimer(float duration)
    {
        if (!float.IsFinite(duration) || duration <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration));
        }

        Duration = duration;

        RemainingTime = duration;
    }

    public void Tick(float deltaTime)
    {
        if (!float.IsFinite(deltaTime) || deltaTime < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaTime));
        }

        if (IsFinished || deltaTime == 0f)
            return;

        int previousSeconds = RemainingSeconds;

        RemainingTime = MathF.Max(
            0f,
            RemainingTime - deltaTime);

        ProgressChanged?.Invoke(Progress);

        if (RemainingSeconds != previousSeconds)
        {
            TimeChanged?.Invoke(RemainingSeconds);
        }

        if (IsFinished)
        {
            Finished?.Invoke();
        }
    }
}