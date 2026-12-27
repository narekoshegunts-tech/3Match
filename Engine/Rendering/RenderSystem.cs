using Engine.Platform.Contracts;
using Engine.Rendering.Primitives;
using Engine.Rendering.Sprites;
using Engine.Rendering.Text;
using Engine.UI;

namespace Engine.Rendering;

internal sealed class RenderSystem
{
    private readonly IGraphicsContext _graphicsContext;
    private readonly ISpriteGraphics _spriteGraphics;
    private readonly IUiGraphics _uiGraphics;

    public RenderSystem(
        IGraphicsContext graphicsContext,
        ISpriteGraphics spriteGraphics,
        IUiGraphics uiGraphics)
    {
        _graphicsContext = graphicsContext;
        _spriteGraphics = spriteGraphics;
        _uiGraphics = uiGraphics;
    }

    public void Render(
        SpriteRegistry sprites,
        UiRegistry ui)
    {
        _graphicsContext.BeginFrame();

        try
        {
            _graphicsContext.Clear();

            DrawSprites(sprites);

            DrawRectangles(ui.Rectangles);

            DrawTexts(ui.Texts);
        }
        finally
        {
            _graphicsContext.EndFrame();
        }
    }

    private void DrawSprites(SpriteRegistry registry)
    {
        var renderers = registry.Ordered();

        ClipRegion? activeClip = null;

        try
        {
            for (int i = 0; i < renderers.Count; i++)
            {
                var renderer = renderers[i];

                if (!renderer.Enabled ||
                    !renderer.GameObject.IsActiveInHierarchy ||
                    renderer.Sprite is null)
                {
                    continue;
                }

                UpdateClip(
                    renderer.ClipRegion,
                    ref activeClip);

                _spriteGraphics.Draw(
                    renderer.Sprite,
                    renderer.GameObject.Transform.WorldMatrix,
                    renderer.Pivot,
                    renderer.Tint);
            }
        }
        finally
        {
            if (activeClip.HasValue)
            {
                _graphicsContext.EndClip();
            }
        }
    }

    private void UpdateClip(
        ClipRegion? requestedClip,
        ref ClipRegion? activeClip)
    {
        if (activeClip == requestedClip)
            return;

        if (activeClip.HasValue)
        {
            _graphicsContext.EndClip();

            activeClip = null;
        }

        if (requestedClip.HasValue)
        {
            _graphicsContext.BeginClip(
                requestedClip.Value);

            activeClip = requestedClip;
        }
    }

    private void DrawRectangles(
        IReadOnlyList<RectangleRenderer> renderers)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            var renderer = renderers[i];

            if (!renderer.Enabled ||
                !renderer.GameObject.IsActiveInHierarchy)
            {
                continue;
            }

            _uiGraphics.DrawRectangle(
                renderer.Size,
                renderer.GameObject.Transform.WorldMatrix,
                renderer.Pivot,
                renderer.Color);
        }
    }

    private void DrawTexts(
        IReadOnlyList<TextRenderer> renderers)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            var renderer = renderers[i];

            if (!renderer.Enabled ||
                !renderer.GameObject.IsActiveInHierarchy)
            {
                continue;
            }

            _uiGraphics.DrawText(
                renderer.Text,
                renderer.FontSize,
                renderer.Spacing,
                renderer.GameObject.Transform.WorldMatrix,
                renderer.Pivot,
                renderer.Color);
        }
    }
}