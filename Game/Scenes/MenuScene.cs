using Engine.Scenes;

using Game.Configuration;
using Game.Presentation.UI;

namespace Game.Scenes;

public sealed class MenuScene : Scene
{
    public override void OnLoad()
    {
        var ui = new UiFactory(Objects);

        ui.CreateText(
            "Title",
            "MATCH 3",
            UiSettings.Menu.TitlePosition,
            UiSettings.Menu.TitleFontSize,
            UiSettings.PrimaryTextColor,
            UiSettings.Menu.TitleSpacing);

        ui.CreateText(
            "Subtitle",
            "PUZZLE GAME",
            UiSettings.Menu.SubtitlePosition,
            UiSettings.Menu.SubtitleFontSize,
            UiSettings.SecondaryTextColor,
            UiSettings.Menu.SubtitleSpacing);

        ui.CreateButton(
            "PlayButton",
            "PLAY",
            UiSettings.Menu.PlayButtonPosition,
            UiSettings.Menu.PlayButtonSize,
            UiSettings.Menu.PlayButtonFontSize,
            Transition.Request<GameScene>,
            UiSettings.Menu.PlayButtonSpacing);
    }
}