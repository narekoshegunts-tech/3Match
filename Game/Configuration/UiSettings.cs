using System.Numerics;

using Engine.Rendering;

namespace Game.Configuration;

public static class UiSettings
{
    public const float DefaultTextSpacing = 2f;

    public static readonly Vector2 CenterPivot =
        new(0.5f, 0.5f);

    public static readonly Vector2 LeftPivot =
        new(0f, 0.5f);

    public static readonly Vector2 RightPivot =
        new(1f, 0.5f);

    public static readonly Color PrimaryTextColor =
        Color.White;

    public static readonly Color SecondaryTextColor =
        new(160, 168, 184);

    public static readonly Color ScoreColor =
        new(245, 207, 72);

    public static readonly Color PanelColor =
        new(40, 47, 60);

    public static readonly Color WarningColor =
        new(239, 83, 80);

    public static readonly Color ButtonNormalColor =
        new(76, 175, 112);

    public static readonly Color ButtonHoveredColor =
        new(96, 199, 132);

    public static readonly Color ButtonPressedColor =
        new(53, 139, 84);

    public static readonly Color ButtonDisabledColor =
        new(119, 126, 136);

    public static class Menu
    {
        public static readonly Vector2 TitlePosition =
            new(400f, 280f);

        public const float TitleFontSize = 76f;
        public const float TitleSpacing = 4f;

        public static readonly Vector2 SubtitlePosition =
            new(400f, 345f);

        public const float SubtitleFontSize = 22f;
        public const float SubtitleSpacing = 6f;

        public static readonly Vector2 PlayButtonPosition =
            new(400f, 480f);

        public static readonly Vector2 PlayButtonSize =
            new(280f, 76f);

        public const float PlayButtonFontSize = 32f;
        public const float PlayButtonSpacing = 3f;
    }

    public static class GameOver
    {
        public static readonly Vector2 CenterPosition =
            new(400f, 400f);

        public static readonly Vector2 OverlaySize =
            new(800f, 800f);

        public static readonly Color OverlayColor =
            new(0, 0, 0, 190);

        public static readonly Vector2 PanelSize =
            new(520f, 390f);

        public static readonly Vector2 TitlePosition =
            new(400f, 285f);

        public const float TitleFontSize = 48f;

        public static readonly Vector2 ScoreLabelPosition =
            new(400f, 365f);

        public const float ScoreLabelFontSize = 22f;

        public static readonly Vector2 ScorePosition =
            new(400f, 420f);

        public const float ScoreFontSize = 64f;

        public static readonly Vector2 OkButtonPosition =
            new(400f, 530f);

        public static readonly Vector2 OkButtonSize =
            new(240f, 68f);

        public const float OkButtonFontSize = 30f;
    }
    
    public static class Hud
    {
        public const int TimerWarningSeconds = 10;

        public const float LabelFontSize = 14f;
        public const float ValueFontSize = 28f;

        public const float TimerBarHeight = 5f;

        public static readonly Vector2 PanelSize =
            new(300f, 52f);

        public static readonly Vector2 ScorePanelPosition =
            new(230f, 34f);

        public static readonly Vector2 ScoreLabelPosition =
            new(94f, 19f);

        public static readonly Vector2 ScoreValuePosition =
            new(94f, 42f);

        public static readonly Vector2 TimerPanelPosition =
            new(570f, 34f);

        public static readonly Vector2 TimerLabelPosition =
            new(706f, 19f);

        public static readonly Vector2 TimerValuePosition =
            new(706f, 42f);

        public static readonly Vector2 TimerBarPosition =
            new(80f, 70f);

        public static readonly Color TimerBarBackgroundColor =
            new(48, 55, 68);

        public static readonly Color TimerBarFillColor =
            new(76, 175, 112);
    }
    
    public static class Board
    {
        public const float CellSize = 80f;

        public const int OriginX = 80;
        public const int OriginY = 80;

        public static readonly Vector2 Origin =
            new(OriginX, OriginY);

        public const float Width =
            GameSettings.BoardWidth * CellSize;

        public const float Height =
            GameSettings.BoardHeight * CellSize;

        public const float ExplosionSize = CellSize * 3f;
    }
}