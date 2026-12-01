using BalatroConsole.Logic.Combinations;
using BalatroConsole.Models;

namespace BalatroConsole.Logic;

// One round of the game: reach the target score before you run out of hands.
public class Round
{
    public const int HandSize = 8;
    public const int DefaultTargetScore = 300;
    public const int DefaultHands = 4;
    public const int DefaultDiscards = 3;

    private readonly Deck _deck;
    private readonly HandEvaluator _evaluator;
    private readonly List<ICard> _discardPile = new();

    public Hand Hand { get; } = new();
    public int Score { get; private set; }
    public int TargetScore { get; }
    public int HandsLeft { get; private set; }
    public int DiscardsLeft { get; private set; }
    public IReadOnlyList<ICard> DiscardPile => _discardPile;
    public int CardsInDeck => _deck.Cards.Count;

    public bool IsWon => Score >= TargetScore;
    // Out of hands, or out of cards, without reaching the target.
    public bool IsLost => !IsWon && (HandsLeft == 0 || Hand.Count == 0);
    public bool IsOver => IsWon || IsLost;

    public Round(Deck deck, HandEvaluator? evaluator = null,
        int targetScore = DefaultTargetScore, int hands = DefaultHands, int discards = DefaultDiscards)
    {
        if (targetScore < 1)
            throw new ArgumentOutOfRangeException(nameof(targetScore), "The target score must be at least 1.");
        if (hands < 1)
            throw new ArgumentOutOfRangeException(nameof(hands), "A round needs at least 1 hand.");
        if (discards < 0)
            throw new ArgumentOutOfRangeException(nameof(discards), "The number of discards can't be negative.");

        _deck = deck;
        _evaluator = evaluator ?? new HandEvaluator(HandCombinations.CreateAll());
        TargetScore = targetScore;
        HandsLeft = hands;
        DiscardsLeft = discards;
        FillHand();
    }

    // Removes the selected cards from the hand, scores them, then refills the hand.
    // Returns the result of this play so the UI can show what happened.
    public ScoreResult PlayHand()
    {
        CheckCanUseSelection();

        List<ICard> played = Hand.RemoveSelected();
        ScoreResult result = _evaluator.Evaluate(played);
        Score += result.Total;
        HandsLeft--;
        FillHand();
        return result;
    }

    // Swaps the selected cards for new ones. They go to the discard pile and don't score.
    public void Discard()
    {
        CheckCanUseSelection();
        if (DiscardsLeft == 0)
            throw new InvalidOperationException("No discards left.");

        _discardPile.AddRange(Hand.RemoveSelected());
        DiscardsLeft--;
        FillHand();
    }

    private void CheckCanUseSelection()
    {
        if (IsOver)
            throw new InvalidOperationException("The round is over.");
        if (Hand.SelectedCards.Count == 0)
            throw new InvalidOperationException("Select at least one card first.");
    }

    // The round is in charge of never letting the hand go over 8 cards.
    // Near the end the deck may have fewer cards than the hand is missing, so only ask for what is left
    // (Deck.Draw throws if you ask for more).
    private void FillHand()
    {
        int missing = HandSize - Hand.Count;
        int toDraw = Math.Min(missing, _deck.Cards.Count);
        if (toDraw > 0)
            Hand.AddCards(_deck.Draw(toDraw));
    }
}
