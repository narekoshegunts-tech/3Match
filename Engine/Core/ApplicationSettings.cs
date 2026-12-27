using Engine.Rendering;

namespace Engine.Core;

public sealed class ApplicationSettings
{
    public string Title { get; set; } = "Game";
    public int Width { get; set; } = 800;
    public int Height { get; set; } = 600;
    
    public int TargetFps { get; set; } = 60;
    public Color BackgroundColor { get; init; } = Color.Black;
}