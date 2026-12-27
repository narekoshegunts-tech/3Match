using System.Numerics;
using Engine.Objects.Components;

namespace Engine.Rendering.Sprites;

public sealed class SpriteRenderer : Component
{
    private int _sortingOrder;

    public Sprite? Sprite { get; set; }

    public bool Enabled { get; set; } = true;

    public Color Tint { get; set; } = Color.White;

    public Vector2 Pivot { get; set; } =
        new Vector2(0.5f, 0.5f);

    public ClipRegion? ClipRegion { get; set; }

    internal event Action? OrderChanged;

    public int SortingOrder
    {
        get => _sortingOrder;

        set
        {
            if (_sortingOrder == value)
                return;

            _sortingOrder = value;

            OrderChanged?.Invoke();
        }
    }
}