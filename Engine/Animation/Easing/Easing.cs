namespace Engine.Animation.Easing;

internal static class Easing
{
    private const float BackOvershoot = 1.70158f;

    public static float Evaluate(Ease ease, float t)
    {
        t = Math.Clamp(t, 0f, 1f);

        return ease switch
        {
            Ease.Linear => t,

            Ease.InQuad => t * t,

            Ease.OutQuad => t * (2f - t),

            Ease.InOutQuad => t < 0.5f
                ? 2f * t * t
                : 1f - 2f * (1f - t) * (1f - t),

            Ease.InCubic => Cube(t),

            Ease.OutCubic => 1f - Cube(1f - t),

            Ease.InOutCubic => t < 0.5f
                ? 4f * Cube(t)
                : 1f - 4f * Cube(1f - t),

            Ease.InBack => t * t *
                           ((BackOvershoot + 1f) * t - BackOvershoot),

            Ease.OutBack => 1f + (t - 1f) * (t - 1f) *
                ((BackOvershoot + 1f) * (t - 1f) + BackOvershoot),

            _ => throw new ArgumentOutOfRangeException(
                nameof(ease), ease, "Unsupported easing mode.")
        };
    }

    private static float Cube(float value)
    {
        return value * value * value;
    }
}