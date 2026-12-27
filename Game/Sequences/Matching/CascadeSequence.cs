using Game.Gameplay.Interaction;
using Game.Gameplay.Matching;
using Game.Gameplay.Tiles;
using Game.Sequences.Board;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Sequences.Matching;

public sealed class CascadeSequence
{
    private readonly GameBoard _board;
    private readonly MatchFinder _matchFinder;
    private readonly MatchResolver _matchResolver;
    private readonly MatchResolutionSequence _resolutionSequence;
    private readonly GravitySequence _gravitySequence;
    private readonly RefillSequence _refillSequence;
    private readonly AvailableMoveFinder _moveFinder;
    private readonly ShuffleSequence _shuffleSequence;

    public CascadeSequence(
        GameBoard board,
        MatchFinder matchFinder,
        MatchResolver matchResolver,
        MatchResolutionSequence resolutionSequence,
        GravitySequence gravitySequence,
        RefillSequence refillSequence,
        AvailableMoveFinder moveFinder,
        ShuffleSequence shuffleSequence)
    {
        _board = board;
        _matchFinder = matchFinder;
        _matchResolver = matchResolver;
        _resolutionSequence = resolutionSequence;
        _gravitySequence = gravitySequence;
        _refillSequence = refillSequence;
        _moveFinder = moveFinder;
        _shuffleSequence = shuffleSequence;
    }

    public Task ExecuteAsync()
    {
        var matches = _matchFinder.FindMatches(_board);

        return ExecuteAsync(matches);
    }

    public async Task ExecuteAsync(
        IReadOnlyList<Match> matches,
        Tile? firstMovedTile = null,
        Tile? secondMovedTile = null)
    {
        while (true)
        {
            while (matches.Count > 0)
            {
                var resolution = _matchResolver.Resolve(
                    _board,
                    matches,
                    firstMovedTile,
                    secondMovedTile);

                firstMovedTile = null;
                secondMovedTile = null;

                await _resolutionSequence.ExecuteAsync(
                    resolution);

                await _gravitySequence.ExecuteAsync();

                await _refillSequence.ExecuteAsync();

                matches = _matchFinder.FindMatches(_board);
            }

            if (_moveFinder.HasAvailableMoves(_board))
                return;

            Console.WriteLine(
                "[Board] No available moves. Shuffling...");

            if (!await _shuffleSequence.ExecuteAsync())
            {
                throw new InvalidOperationException(
                    "Failed to shuffle the board into a playable state.");
            }

            matches = _matchFinder.FindMatches(_board);
        }
    }
}