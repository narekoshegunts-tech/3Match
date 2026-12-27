using Engine.Scenes;
using Engine.Rendering;

using Game.Configuration;

using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Gravity;
using Game.Gameplay.Interaction;
using Game.Gameplay.Matching;
using Game.Gameplay.Session;
using Game.Gameplay.Tiles;
using Game.Input;

using Game.Presentation.Board;
using Game.Presentation.Bonuses;
using Game.Presentation.HUD;
using Game.Presentation.Screens;
using Game.Presentation.Tiles;
using Game.Presentation.UI;

using Game.Sequences;
using Game.Sequences.Board;
using Game.Sequences.Bonuses;
using Game.Sequences.Matching;
using Game.Sequences.Session;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Scenes;

public sealed class GameScene : Scene
{
    private Task _sessionTask = Task.CompletedTask;

    public override void OnLoad()
    {
        var random = new Random();

        var tilePool = new TilePool(
            GameSettings.TilePoolCapacity);

        var board = CreateBoard(
            random,
            tilePool);

        var layout = new BoardLayout(
            UiSettings.Board.Origin,
            UiSettings.Board.CellSize);

        var clipRegion = new ClipRegion(
            UiSettings.Board.OriginX,
            UiSettings.Board.OriginY,
            (int)UiSettings.Board.Width,
            (int)UiSettings.Board.Height);

        var boardView = CreateBoardView(
            layout,
            clipRegion);

        var score = new Score();

        var timer = new GameTimer(
            GameSettings.GameDuration);

        var ui = new UiFactory(Objects);

        var hudFactory = new HudFactory(
            ui,
            UiSettings.Board.Width);

        hudFactory.Create(score, timer);

        var tileRemoval = new TileRemoval(board);

        var resolutionSequence = CreateResolutionSequence(
            board,
            layout,
            boardView,
            tileRemoval,
            tilePool,
            clipRegion);

        var matchFinder = new MatchFinder();

        var cascadeSequence = CreateCascadeSequence(
            board,
            boardView,
            tilePool,
            random,
            matchFinder,
            resolutionSequence);

        var swapSequence = CreateSwapSequence(
            board,
            boardView,
            matchFinder,
            cascadeSequence);

        var interaction = CreateBoardInteraction(
            board,
            layout,
            boardView,
            swapSequence);

        var entranceSequence = new BoardEntranceSequence(
            board,
            boardView,
            AnimationSettings.EntranceDuration,
            AnimationSettings.EntranceColumnDelay,
            AnimationSettings.EntranceTileDelay);

        var timerSequence = new TimerSequence(timer);

        var session = new GameSessionSequence(
            entranceSequence,
            cascadeSequence,
            timerSequence,
            interaction,
            score,
            timer,
            tileRemoval,
            GameSettings.PointsPerTile);

        var gameOverView = new GameOverView(ui);

        _sessionTask = RunSessionAsync(
            session,
            interaction,
            gameOverView);
    }

    private static GameBoard CreateBoard(
        Random random,
        TilePool tilePool)
    {
        var generator = new BoardGenerator(
            random,
            tilePool);

        return generator.Generate(
            GameSettings.BoardWidth,
            GameSettings.BoardHeight);
    }

    private BoardView CreateBoardView(
        BoardLayout layout,
        ClipRegion clipRegion)
    {
        _ = new BoardBackground(
            Objects,
            Assets,
            layout,
            GameSettings.BoardWidth,
            GameSettings.BoardHeight);

        var appearanceProvider =
            new TileAppearanceProvider(Assets);

        var factory = new TileViewFactory(
            Objects,
            clipRegion);

        return new BoardView(
            layout,
            factory,
            appearanceProvider);
    }

    private MatchResolutionSequence CreateResolutionSequence(
        GameBoard board,
        BoardLayout layout,
        BoardView view,
        TileRemoval tileRemoval,
        TilePool tilePool,
        ClipRegion clipRegion)
    {
        var bonusArea = new BonusArea(board);

        var destroyerFactory = new DestroyerViewFactory(
            Objects,
            Assets,
            clipRegion);

        var explosionFactory = new ExplosionViewFactory(
            Objects,
            Assets,
            clipRegion);

        var lineSequence = new LineSequence(
            bonusArea,
            layout,
            destroyerFactory,
            AnimationSettings.DestroyerSecondsPerCell);

        var bombSequence = new BombSequence(
            bonusArea,
            layout,
            explosionFactory,
            AnimationSettings.BombDelay,
            AnimationSettings.ExplosionDuration,
            UiSettings.Board.ExplosionSize);

        var removalSequence = new TileRemovalSequence(
            tileRemoval,
            tilePool,
            view,
            AnimationSettings.RemovalDuration);

        var activationSequence = new BonusActivationSequence(
            board,
            removalSequence,
            lineSequence,
            bombSequence);

        return new MatchResolutionSequence(
            activationSequence,
            view,
            AnimationSettings.RemovalDuration,
            AnimationSettings.AppearanceDuration);
    }

    private static CascadeSequence CreateCascadeSequence(
        GameBoard board,
        BoardView view,
        TilePool tilePool,
        Random random,
        MatchFinder matchFinder,
        MatchResolutionSequence resolutionSequence)
    {
        var matchResolver = new MatchResolver();

        var gravity = new GravitySystem(board);

        var refill = new BoardRefill(
            board,
            tilePool,
            random);

        var gravitySequence = new GravitySequence(
            gravity,
            view,
            AnimationSettings.SecondsPerCell);

        var refillSequence = new RefillSequence(
            refill,
            view,
            board.Width,
            AnimationSettings.SecondsPerCell);

        var moveFinder = new AvailableMoveFinder();

        var shuffler = new BoardShuffler(
            random,
            moveFinder);

        var shuffleSequence = new ShuffleSequence(
            board,
            shuffler,
            view,
            AnimationSettings.ShuffleDuration);

        return new CascadeSequence(
            board,
            matchFinder,
            matchResolver,
            resolutionSequence,
            gravitySequence,
            refillSequence,
            moveFinder,
            shuffleSequence);
    }

    private static SwapSequence CreateSwapSequence(
        GameBoard board,
        BoardView view,
        MatchFinder matchFinder,
        CascadeSequence cascadeSequence)
    {
        var swap = new TileSwap(
            board,
            matchFinder);

        return new SwapSequence(
            swap,
            view,
            cascadeSequence,
            AnimationSettings.SwapDuration);
    }

    private BoardInteraction CreateBoardInteraction(
        GameBoard board,
        BoardLayout layout,
        BoardView view,
        SwapSequence swapSequence)
    {
        var selection = new TileSelection(board);

        var input = new BoardInput(layout);

        var inputObject = Objects.Create("BoardInput");

        inputObject.AddComponent(input);

        return new BoardInteraction(
            input,
            selection,
            view,
            swapSequence,
            LifetimeToken,
            HandleSessionError);
    }

    private async Task RunSessionAsync(
        GameSessionSequence session,
        BoardInteraction interaction,
        GameOverView gameOverView)
    {
        try
        {
            await session.ExecuteAsync(
                finalScore => gameOverView.Show(
                    finalScore,
                    Transition.Request<MenuScene>),
                LifetimeToken);
        }
        catch (OperationCanceledException)
            when (LifetimeToken.IsCancellationRequested)
        {
            // Scene is unloading.
        }
        catch (Exception exception)
        {
            if (!LifetimeToken.IsCancellationRequested)
                interaction.Disable();

            HandleSessionError(exception);
        }
    }

    private void HandleSessionError(Exception exception)
    {
        Console.Error.WriteLine(exception);

        if (LifetimeToken.IsCancellationRequested)
            return;

        Transition.Request<MenuScene>();
    }
}