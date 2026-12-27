using System.Numerics;
using Engine.Objects.Components;

namespace Engine.Rendering.Primitives;

public sealed class RectangleRenderer : Component
{
    public Vector2 Size { get; set; } = new(200, 60);

    public Vector2 Pivot { get; set; } = new(0.5f, 0.5f);

    public Color Color { get; set; } = Color.White;

    public bool Enabled { get; set; } = true;
}