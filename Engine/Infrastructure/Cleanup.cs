using System.Runtime.ExceptionServices;

namespace Engine.Infrastructure;

internal static class Cleanup
{
    public static void Run(params Action[] actions)
    {
        List<Exception>? exceptions = null;

        foreach (var action in actions)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                exceptions ??= new List<Exception>();

                exceptions.Add(exception);
            }
        }

        if (exceptions is null)
            return;

        if (exceptions.Count == 1)
        {
            ExceptionDispatchInfo
                .Capture(exceptions[0])
                .Throw();
        }

        throw new AggregateException(exceptions);
    }
}