using System.Numerics;
using Engine.Rendering;
using Engine.Rendering.Sprites;

namespace Engine.Platform.Contracts;

public interface ISpriteGraphics
{
    Sprite Load(string path);
    
    void Draw(Sprite sprite,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color tint);
}