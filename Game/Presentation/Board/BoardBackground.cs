using System.Numerics;
using Engine.Assets;
using Engine.Objects;
using Engine.Rendering.Sprites;

namespace Game.Presentation.Board;

public sealed class BoardBackground
{
    private readonly GameObject _gameObject;

    public BoardBackground(
        GameObjectFactory objects,
        SpriteAssets assets,
        BoardLayout layout,
        int width,
        int height)
    {
        Sprite sprite = assets.Load(
            "Assets/Board/background.png");

        _gameObject = objects.Create("BoardBackground");

        _gameObject.Transform.Position =
            layout.Origin;

        _gameObject.Transform.LocalScale = new Vector2(
            width * layout.CellSize / sprite.Width,
            height * layout.CellSize / sprite.Height);

        _gameObject.AddComponent(new SpriteRenderer
        {
            Sprite = sprite,
            Pivot = Vector2.Zero,
            SortingOrder = 0
        });
    }

    public void Destroy()
    {
        _gameObject.Destroy();
    }
}