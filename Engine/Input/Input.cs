using System.Numerics;
using Engine.Platform.Contracts;

namespace Engine.Input;

public static class Input
{
    private static IInputSource? _source;

    private static IInputSource Source =>
        _source ?? throw new InvalidOperationException(
            "Input is not initialized.");

    public static Vector2 MousePosition =>
        Source.MousePosition;

    public static bool GetMouseButtonDown(MouseButton button)
    {
        return Source.IsMouseButtonPressed(button);
    }

    public static bool GetMouseButton(MouseButton button)
    {
        return Source.IsMouseButtonDown(button);
    }

    public static bool GetMouseButtonUp(MouseButton button)
    {
        return Source.IsMouseButtonReleased(button);
    }

    public static bool GetKeyDown(KeyCode key)
    {
        return Source.IsKeyPressed(key);
    }

    public static bool GetKey(KeyCode key)
    {
        return Source.IsKeyDown(key);
    }

    public static bool GetKeyUp(KeyCode key)
    {
        return Source.IsKeyReleased(key);
    }

    internal static void Initialize(IInputSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (_source is not null)
            throw new InvalidOperationException(
                "Input is already initialized.");

        _source = source;
    }

    internal static void Reset()
    {
        _source = null;
    }
}