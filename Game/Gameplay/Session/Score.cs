namespace Game.Gameplay.Session;

public sealed class Score
{
    public int Value { get; private set; }

    public event Action<int>? ScoreChanged;

    public void Add(int amount)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(amount);

        Value += amount;

        ScoreChanged?.Invoke(Value);
    }
}