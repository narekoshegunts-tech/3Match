using Engine.Rendering;
using Engine.Rendering.Sprites;

namespace Game.Presentation.Tiles;

public readonly record struct TileAppearance(
    Sprite Sprite,
    Color Tint,
    float Rotation);