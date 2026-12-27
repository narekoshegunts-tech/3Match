using System.Numerics;
using Engine.Rendering;

namespace Engine.Platform.Contracts;

internal interface IUiGraphics
{
    void DrawRectangle(
        Vector2 size,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color color);

    void DrawText(
        string text,
        float fontSize,
        float spacing,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color color);
}