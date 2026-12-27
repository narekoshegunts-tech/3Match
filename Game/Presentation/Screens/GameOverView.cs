using Game.Configuration;
using Game.Presentation.UI;

namespace Game.Presentation.Screens;

public sealed class GameOverView
{
    private readonly UiFactory _ui;

    public GameOverView(UiFactory ui)
    {
        _ui = ui;
    }

    public void Show(int score, Action onOk)
    {
        _ui.CreateRectangle(
            "GameOverOverlay",
            UiSettings.GameOver.CenterPosition,
            UiSettings.GameOver.OverlaySize,
            UiSettings.GameOver.OverlayColor);

        _ui.CreateRectangle(
            "GameOverPanel",
            UiSettings.GameOver.CenterPosition,
            UiSettings.GameOver.PanelSize,
            UiSettings.PanelColor);

        _ui.CreateText(
            "GameOverTitle",
            "GAME OVER",
            UiSettings.GameOver.TitlePosition,
            UiSettings.GameOver.TitleFontSize,
            UiSettings.PrimaryTextColor);

        _ui.CreateText(
            "FinalScoreLabel",
            "FINAL SCORE",
            UiSettings.GameOver.ScoreLabelPosition,
            UiSettings.GameOver.ScoreLabelFontSize,
            UiSettings.SecondaryTextColor);

        _ui.CreateText(
            "FinalScore",
            score.ToString(),
            UiSettings.GameOver.ScorePosition,
            UiSettings.GameOver.ScoreFontSize,
            UiSettings.ScoreColor);

        _ui.CreateButton(
            "OkButton",
            "OK",
            UiSettings.GameOver.OkButtonPosition,
            UiSettings.GameOver.OkButtonSize,
            UiSettings.GameOver.OkButtonFontSize,
            onOk);
    }
}