using System.Numerics;
using Engine.Input;
using Engine.Platform.Contracts;
using NativeMouseButton = Raylib_cs.MouseButton;
using NativeKeyboardKey = Raylib_cs.KeyboardKey;

namespace Engine.Platform.Raylib;

internal sealed class RaylibInputSource : IInputSource
{
    public Vector2 MousePosition =>
        Raylib_cs.Raylib.GetMousePosition();

    public bool IsMouseButtonPressed(MouseButton button)
    {
        return Raylib_cs.Raylib.IsMouseButtonPressed(
            ConvertButton(button));
    }

    public bool IsMouseButtonDown(MouseButton button)
    {
        return Raylib_cs.Raylib.IsMouseButtonDown(
            ConvertButton(button));
    }

    public bool IsMouseButtonReleased(MouseButton button)
    {
        return Raylib_cs.Raylib.IsMouseButtonReleased(
            ConvertButton(button));
    }

    public bool IsKeyPressed(KeyCode key)
    {
        return Raylib_cs.Raylib.IsKeyPressed(
            ConvertKey(key));
    }

    public bool IsKeyDown(KeyCode key)
    {
        return Raylib_cs.Raylib.IsKeyDown(
            ConvertKey(key));
    }

    public bool IsKeyReleased(KeyCode key)
    {
        return Raylib_cs.Raylib.IsKeyReleased(
            ConvertKey(key));
    }

    private static NativeMouseButton ConvertButton(
        MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => NativeMouseButton.Left,
            MouseButton.Right => NativeMouseButton.Right,
            MouseButton.Middle => NativeMouseButton.Middle,

            _ => throw new ArgumentOutOfRangeException(
                nameof(button))
        };
    }

    private static NativeKeyboardKey ConvertKey(KeyCode key)
    {
        return key switch
        {
            KeyCode.W => NativeKeyboardKey.W,
            KeyCode.A => NativeKeyboardKey.A,
            KeyCode.S => NativeKeyboardKey.S,
            KeyCode.D => NativeKeyboardKey.D,

            KeyCode.Up => NativeKeyboardKey.Up,
            KeyCode.Down => NativeKeyboardKey.Down,
            KeyCode.Left => NativeKeyboardKey.Left,
            KeyCode.Right => NativeKeyboardKey.Right,

            KeyCode.Space => NativeKeyboardKey.Space,
            KeyCode.Enter => NativeKeyboardKey.Enter,
            KeyCode.Escape => NativeKeyboardKey.Escape,

            _ => throw new ArgumentOutOfRangeException(
                nameof(key))
        };
    }
}