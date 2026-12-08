using BalatroConsole.Logic.Combinations;
using BalatroConsole.Logic.Scoring;
using BalatroConsole.Models;
using BalatroConsole.Models.Cards;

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

    // Scores the selected cards, then refills the hand.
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

    // Swaps the selected cards for new ones without scoring them.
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

    // Fills the hand up to 8 cards, or fewer if the deck is almost empty.
    private void FillHand()
    {
        int missing = HandSize - Hand.Count;
        int toDraw = Math.Min(missing, _deck.Cards.Count);
        if (toDraw > 0)
            Hand.AddCards(_deck.Draw(toDraw));
    }
}
