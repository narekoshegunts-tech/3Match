using Engine.Infrastructure.Collections;
using Engine.Objects;
using Engine.Objects.Components;
using Engine.Rendering.Primitives;
using Engine.Rendering.Text;

namespace Engine.UI;

internal sealed class UiRegistry
{
    private readonly DenseSet<TextRenderer> _texts = new();

    private readonly DenseSet<RectangleRenderer> _rectangles = new();

    public IReadOnlyList<TextRenderer> Texts =>
        _texts.Items;

    public IReadOnlyList<RectangleRenderer> Rectangles =>
        _rectangles.Items;

    public void Observe(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded += Register;

        gameObject.Events.ComponentDestroyed += Remove;

        gameObject.Events.DestructionCompleted += StopObserving;
    }

    private void StopObserving(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded -= Register;

        gameObject.Events.ComponentDestroyed -= Remove;

        gameObject.Events.DestructionCompleted -= StopObserving;
    }

    private void Register(Component component)
    {
        switch (component)
        {
            case TextRenderer text:
                _texts.Add(text);
                break;

            case RectangleRenderer rectangle:
                _rectangles.Add(rectangle);
                break;
        }
    }

    private void Remove(Component component)
    {
        switch (component)
        {
            case TextRenderer text:
                _texts.Remove(text);
                break;

            case RectangleRenderer rectangle:
                _rectangles.Remove(rectangle);
                break;
        }
    }
}