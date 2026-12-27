using Engine.Core;
using Engine.Rendering;
using Game.Scenes;

var settings = new ApplicationSettings
{
    Title = "Match 3",
    Width = 800,
    Height = 800,
    TargetFps = 60,
    BackgroundColor = new Color(21, 24, 32, 255)
};

var application = new Application(settings);

application.Run(new MenuScene());