using Engine.Core;
using Engine.Platform.Contracts;

namespace Engine.Platform.Raylib;

internal sealed class RaylibWindow: IWindow
{
    public bool ShouldClose => Raylib_cs.Raylib.WindowShouldClose();
    
    public RaylibWindow(ApplicationSettings settings)
    {
        Raylib_cs.Raylib.InitWindow(
            settings.Width, 
            settings.Height, 
            settings.Title
            );
        
        Raylib_cs.Raylib.SetTargetFPS(settings.TargetFps);
    }
    
    public void Dispose()
    {
        Raylib_cs.Raylib.CloseWindow();
    }
}