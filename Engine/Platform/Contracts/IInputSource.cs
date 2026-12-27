using System.Numerics;
using Engine.Input;

namespace Engine.Platform.Contracts;

public interface IInputSource
{
    Vector2 MousePosition { get; }
    
    bool IsMouseButtonPressed(MouseButton button);
    bool IsMouseButtonDown(MouseButton button);
    bool IsMouseButtonReleased(MouseButton button);

    bool IsKeyPressed(KeyCode keycode);
    bool IsKeyDown(KeyCode keycode);
    bool IsKeyReleased(KeyCode keycode);
}