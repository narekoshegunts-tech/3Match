using System.Numerics;
using Engine.Platform.Contracts;
using Engine.Rendering.Sprites;
using Raylib_cs;
using Color = Engine.Rendering.Color;
using RaylibColor = Raylib_cs.Color;

namespace Engine.Platform.Raylib.Graphics;

internal sealed class RaylibSpriteGraphics : ISpriteGraphics
{
    public Sprite Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                "Sprite file not found.",
                path);
        }

        var texture = Raylib_cs.Raylib.LoadTexture(path);

        if (texture.Id == 0)
        {
            throw new InvalidOperationException(
                $"Failed to load texture: {path}");
        }

        return new TextureSprite(texture);
    }

    public void Draw(
        Sprite sprite,
        Matrix3x2 matrix,
        Vector2 pivot,
        Color tint)
    {
        if (sprite is not TextureSprite textureSprite)
        {
            throw new ArgumentException(
                "Unsupported sprite type.",
                nameof(sprite));
        }

        if (textureSprite.IsReleased)
        {
            throw new ObjectDisposedException(
                nameof(sprite));
        }

        var xAxis = new Vector2(
            matrix.M11,
            matrix.M12);

        var yAxis = new Vector2(
            matrix.M21,
            matrix.M22);

        float scaleX = xAxis.Length();
        float scaleY = yAxis.Length();

        if (scaleX == 0f || scaleY == 0f)
            return;

        float dot = Vector2.Dot(
            xAxis / scaleX,
            yAxis / scaleY);

        if (MathF.Abs(dot) > 0.0001f
            || matrix.GetDeterminant() < 0f)
        {
            throw new NotSupportedException(
                "Shear and reflection are not supported.");
        }

        float rotation = MathF.Atan2(
            xAxis.Y,
            xAxis.X);

        float rotationDegrees =
            rotation * 180f / MathF.PI;

        float width = sprite.Width * scaleX;
        float height = sprite.Height * scaleY;

        var source = new Rectangle(
            0f,
            0f,
            sprite.Width,
            sprite.Height);

        var destination = new Rectangle(
            matrix.M31,
            matrix.M32,
            width,
            height);

        var origin = new Vector2(
            pivot.X * width,
            pivot.Y * height);

        var raylibTint = new RaylibColor(
            tint.R,
            tint.G,
            tint.B,
            tint.A);

        Raylib_cs.Raylib.DrawTexturePro(
            textureSprite.Texture,
            source,
            destination,
            origin,
            rotationDegrees,
            raylibTint);
    }

    private sealed class TextureSprite : Sprite
    {
        public Texture2D Texture { get; }

        public bool IsReleased { get; private set; }

        public override int Width => Texture.Width;

        public override int Height => Texture.Height;

        public TextureSprite(Texture2D texture)
        {
            Texture = texture;
        }

        internal override void Release()
        {
            if (IsReleased)
                return;

            IsReleased = true;

            Raylib_cs.Raylib.UnloadTexture(Texture);
        }
    }
}