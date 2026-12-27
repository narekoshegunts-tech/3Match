using Engine.Core;
using Engine.Scheduling;
using Game.Gameplay.Session;

namespace Game.Sequences.Session;

public sealed class TimerSequence
{
    private readonly GameTimer _timer;

    public TimerSequence(GameTimer timer)
    {
        _timer = timer;
    }

    public async Task ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        double previousTime = Time.ElapsedTime;

        while (!_timer.IsFinished)
        {
            await Scheduler.NextFrame(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            double currentTime = Time.ElapsedTime;

            float deltaTime = (float)(
                currentTime - previousTime);

            previousTime = currentTime;

            _timer.Tick(deltaTime);
        }
    }
}