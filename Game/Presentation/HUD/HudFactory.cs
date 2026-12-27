using System.Numerics;

using Game.Configuration;
using Game.Gameplay.Session;
using Game.Presentation.UI;

namespace Game.Presentation.HUD;

public sealed class HudFactory
{
    private readonly UiFactory _ui;
    private readonly float _width;

    public HudFactory(
        UiFactory ui,
        float width)
    {
        _ui = ui;
        _width = width;
    }

    public void Create(
        Score score,
        GameTimer timer)
    {
        CreateScoreView(score);

        CreateTimerView(timer);

        CreateTimerBar(timer);
    }

    private void CreateScoreView(Score score)
    {
        _ui.CreateRectangle(
            "ScorePanel",
            UiSettings.Hud.ScorePanelPosition,
            UiSettings.Hud.PanelSize,
            UiSettings.PanelColor);

        _ui.CreateText(
            "ScoreLabel",
            "SCORE",
            UiSettings.Hud.ScoreLabelPosition,
            UiSettings.Hud.LabelFontSize,
            UiSettings.SecondaryTextColor,
            pivot: UiSettings.LeftPivot);

        var renderer = _ui.CreateText(
            "ScoreValue",
            string.Empty,
            UiSettings.Hud.ScoreValuePosition,
            UiSettings.Hud.ValueFontSize,
            UiSettings.ScoreColor,
            pivot: UiSettings.LeftPivot);

        var view = new ScoreView(renderer);

        score.ScoreChanged += view.SetScore;

        view.SetScore(score.Value);
    }

    private void CreateTimerView(GameTimer timer)
    {
        _ui.CreateRectangle(
            "TimerPanel",
            UiSettings.Hud.TimerPanelPosition,
            UiSettings.Hud.PanelSize,
            UiSettings.PanelColor);

        _ui.CreateText(
            "TimerLabel",
            "TIME",
            UiSettings.Hud.TimerLabelPosition,
            UiSettings.Hud.LabelFontSize,
            UiSettings.SecondaryTextColor,
            pivot: UiSettings.RightPivot);

        var renderer = _ui.CreateText(
            "TimerValue",
            string.Empty,
            UiSettings.Hud.TimerValuePosition,
            UiSettings.Hud.ValueFontSize,
            UiSettings.PrimaryTextColor,
            pivot: UiSettings.RightPivot);

        var view = new TimerView(
            renderer,
            normalColor: UiSettings.PrimaryTextColor,
            warningColor: UiSettings.WarningColor,
            warningThreshold:
                UiSettings.Hud.TimerWarningSeconds);

        timer.TimeChanged += view.SetTime;

        view.SetTime(timer.RemainingSeconds);
    }

    private void CreateTimerBar(GameTimer timer)
    {
        var size = new Vector2(
            _width,
            UiSettings.Hud.TimerBarHeight);

        _ui.CreateRectangle(
            "TimerBarBackground",
            UiSettings.Hud.TimerBarPosition,
            size,
            UiSettings.Hud.TimerBarBackgroundColor,
            UiSettings.LeftPivot);

        var fill = _ui.CreateRectangle(
            "TimerBarFill",
            UiSettings.Hud.TimerBarPosition,
            size,
            UiSettings.Hud.TimerBarFillColor,
            UiSettings.LeftPivot);

        var view = new TimerBarView(
            fill,
            normalColor:
                UiSettings.Hud.TimerBarFillColor,
            warningColor:
                UiSettings.WarningColor,
            warningThreshold:
                UiSettings.Hud.TimerWarningSeconds /
                timer.Duration);

        timer.ProgressChanged += view.SetProgress;

        view.SetProgress(timer.Progress);
    }
}