using System.Numerics;
using Engine.Animation.Internal;
using Engine.Objects.Components;
using Engine.Scenes.Management;

namespace Engine.Animation;

public static class Tween
{
    private static SceneContext? _context;

    internal static void Initialize(SceneContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (_context is not null)
        {
            throw new InvalidOperationException(
                "Tween is already initialized.");
        }

        _context = context;
    }

    internal static void Reset()
    {
        _context = null;
    }

    public static TweenHandle MoveTo(
        Transform transform,
        Vector2 target,
        float duration)
    {
        return Create(
            transform,
            transform.Position,
            target,
            duration,
            value => transform.Position = value,
            Vector2.Lerp);
    }

    public static TweenHandle MoveLocalTo(
        Transform transform,
        Vector2 target,
        float duration)
    {
        return Create(
            transform,
            transform.LocalPosition,
            target,
            duration,
            value => transform.LocalPosition = value,
            Vector2.Lerp);
    }

    public static TweenHandle ScaleTo(
        Transform transform,
        Vector2 target,
        float duration)
    {
        return Create(
            transform,
            transform.LocalScale,
            target,
            duration,
            value => transform.LocalScale = value,
            Vector2.Lerp);
    }

    public static TweenHandle RotateTo(
        Transform transform,
        float target,
        float duration)
    {
        return Create(
            transform,
            transform.LocalRotation,
            target,
            duration,
            value => transform.LocalRotation = value,
            Lerp);
    }

    private static TweenHandle Create<T>(
        Transform transform,
        T from,
        T to,
        float duration,
        Action<T> setter,
        Func<T, T, float, T> interpolate)
    {
        var scene = _context?.ActiveScene
            ?? throw new InvalidOperationException(
                "There is no active scene.");

        var owner = transform.GameObject;

        if (!scene.Owns(owner))
        {
            throw new InvalidOperationException(
                "Tween owner belongs to another scene.");
        }

        var tween = new TweenAnimation<T>(
            owner,
            from,
            to,
            duration,
            setter,
            interpolate);

        return scene.Tweens.Add(tween);
    }

    private static float Lerp(
        float from,
        float to,
        float t)
    {
        return from + (to - from) * t;
    }
}