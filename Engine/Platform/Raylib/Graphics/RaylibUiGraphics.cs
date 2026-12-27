using System.Numerics;
using Engine.Platform.Contracts;
using Engine.Rendering;
using Native = Raylib_cs.Raylib;
using NativeColor = Raylib_cs.Color;
using NativeRectangle = Raylib_cs.Rectangle;

namespace Engine.Platform.Raylib.Graphics;

internal sealed class RaylibUiGraphics : IUiGraphics
{
    public void DrawRectangle(
        Vector2 size,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color color)
    {
        if (!TryDecompose(matrix, out var scale, out var rotation))
            return;

        var scaledSize = size * scale;

        var rectangle = new NativeRectangle(
            matrix.M31,
            matrix.M32,
            scaledSize.X,
            scaledSize.Y);

        Native.DrawRectanglePro(
            rectangle,
            scaledSize * pivot,
            rotation,
            ConvertColor(color));
    }

    public void DrawText(
        string text,
        float fontSize,
        float spacing,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color color)
    {
        if (string.IsNullOrEmpty(text) || fontSize <= 0)
            return;

        if (!TryDecompose(matrix, out var scale, out var rotation))
            return;

        if (MathF.Abs(scale.X - scale.Y) > 0.0001f)
        {
            throw new NotSupportedException(
                "Non-uniform text scaling is not supported.");
        }

        var font = Native.GetFontDefault();

        var scaledFontSize = fontSize * scale.X;
        var scaledSpacing = spacing * scale.X;

        var size = Native.MeasureTextEx(
            font,
            text,
            scaledFontSize,
            scaledSpacing);

        Native.DrawTextPro(
            font,
            text,
            matrix.Translation,
            size * pivot,
            rotation,
            scaledFontSize,
            scaledSpacing,
            ConvertColor(color));
    }

    private static NativeColor ConvertColor(Color color)
    {
        return new NativeColor(
            color.R,
            color.G,
            color.B,
            color.A);
    }

    private static bool TryDecompose(
        Matrix3x2 matrix,
        out Vector2 scale,
        out float rotation)
    {
        var xAxis = new Vector2(matrix.M11, matrix.M12);
        var yAxis = new Vector2(matrix.M21, matrix.M22);

        scale = new Vector2(
            xAxis.Length(),
            yAxis.Length());

        rotation = 0f;

        if (scale.X == 0f || scale.Y == 0f)
            return false;

        var dot = Vector2.Dot(
            xAxis / scale.X,
            yAxis / scale.Y);

        if (MathF.Abs(dot) > 0.0001f ||
            matrix.GetDeterminant() < 0f)
        {
            throw new NotSupportedException(
                "Shear and reflection are not supported.");
        }

        rotation = MathF.Atan2(xAxis.Y, xAxis.X)
                   * 180f / MathF.PI;

        return true;
    }
}