using BalatroConsole.Logic.Combinations;
using BalatroConsole.Models;
using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Scoring;

// Finds the strongest combination in the played cards and has the ScoreCalculator score it.
public class HandEvaluator
{
    private readonly List<IHandCombination> _combinations;
    private readonly ScoreCalculator _calculator = new();

    public HandEvaluator(IEnumerable<IHandCombination> combinations)
    {
        // Strongest first, so the first match is always the best one.
        _combinations = combinations.OrderByDescending(c => c.Type).ToList();

        if (_combinations.Count == 0)
            throw new ArgumentException("At least one combination is needed.", nameof(combinations));
    }

    public ScoreResult Evaluate(IReadOnlyList<ICard> playedCards)
    {
        if (playedCards.Count == 0)
            throw new ArgumentException("Play at least one card.", nameof(playedCards));

        IHandCombination combination = _combinations.First(c => c.Matches(playedCards));

        IReadOnlyList<ICard> scoringCards = combination.GetScoringCards(playedCards);
        Score score = _calculator.Calculate(combination, scoringCards);

        return new ScoreResult(combination, scoringCards, score.Points, score.Multiplier);
    }
}
