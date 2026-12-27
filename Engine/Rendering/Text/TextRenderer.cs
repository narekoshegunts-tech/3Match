using System.Numerics;
using Engine.Objects.Components;

namespace Engine.Rendering.Text;

public sealed class TextRenderer : Component
{
    public string Text { get; set; } = string.Empty;

    public float FontSize { get; set; } = 24f;

    public float Spacing { get; set; } = 1f;

    public Color Color { get; set; } = Color.White;

    public Vector2 Pivot { get; set; } = new(0.5f, 0.5f);

    public bool Enabled { get; set; } = true;
}