namespace Engine.Core;

public static class Time
{
    public static float DeltaTime { get; private set; }

    public static double ElapsedTime { get; private set; }

    public static ulong FrameCount { get; private set; }

    internal static void Update(float deltaTime)
    {
        DeltaTime = deltaTime;

        ElapsedTime += deltaTime;

        FrameCount++;
    }

    internal static void Reset()
    {
        DeltaTime = 0f;

        ElapsedTime = 0d;

        FrameCount = 0;
    }
}