using Engine.Rendering.Text;

namespace Game.Presentation.HUD;

public sealed class ScoreView
{
    private readonly TextRenderer _renderer;

    public ScoreView(TextRenderer renderer)
    {
        _renderer = renderer;
    }

    public void SetScore(int score)
    {
        _renderer.Text = score.ToString();
    }
}