using System.Numerics;

using Engine.Objects;
using Engine.Rendering;
using Engine.Rendering.Primitives;
using Engine.Rendering.Text;
using Engine.UI;

using Game.Configuration;

namespace Game.Presentation.UI;

public sealed class UiFactory
{
    private readonly GameObjectFactory _objects;

    public UiFactory(GameObjectFactory objects)
    {
        _objects = objects;
    }

    public TextRenderer CreateText(
        string name,
        string text,
        Vector2 position,
        float fontSize,
        Color color,
        float spacing = UiSettings.DefaultTextSpacing,
        Vector2? pivot = null)
    {
        var gameObject = _objects.Create(name);

        gameObject.Transform.Position = position;

        var renderer = new TextRenderer
        {
            Text = text,
            FontSize = fontSize,
            Spacing = spacing,
            Pivot = pivot ?? UiSettings.CenterPivot,
            Color = color
        };

        gameObject.AddComponent(renderer);

        return renderer;
    }

    public RectangleRenderer CreateRectangle(
        string name,
        Vector2 position,
        Vector2 size,
        Color color,
        Vector2? pivot = null)
    {
        var gameObject = _objects.Create(name);

        gameObject.Transform.Position = position;

        var renderer = new RectangleRenderer
        {
            Size = size,
            Color = color,
            Pivot = pivot ?? UiSettings.CenterPivot
        };

        gameObject.AddComponent(renderer);

        return renderer;
    }

    public Button CreateButton(
        string name,
        string label,
        Vector2 position,
        Vector2 size,
        float fontSize,
        Action onClick,
        float spacing = UiSettings.DefaultTextSpacing)
    {
        var gameObject = _objects.Create(name);

        gameObject.Transform.Position = position;

        var background = new RectangleRenderer
        {
            Size = size,
            Color = UiSettings.ButtonNormalColor
        };

        var text = new TextRenderer
        {
            Text = label,
            FontSize = fontSize,
            Spacing = spacing,
            Color = UiSettings.PrimaryTextColor
        };

        var button = new Button
        {
            Size = size
        };

        gameObject.AddComponent(background);
        gameObject.AddComponent(text);
        gameObject.AddComponent(button);

        _ = new ButtonView(
            button,
            background,
            UiSettings.ButtonNormalColor,
            UiSettings.ButtonHoveredColor,
            UiSettings.ButtonPressedColor,
            UiSettings.ButtonDisabledColor);

        button.Clicked += onClick;

        return button;
    }
}