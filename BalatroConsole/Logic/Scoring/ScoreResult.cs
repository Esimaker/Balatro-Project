using BalatroConsole.Logic.Combinations;
using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Scoring;

// The outcome of scoring one played hand.
public class ScoreResult
{
    public IHandCombination Combination { get; }

    public IReadOnlyList<ICard> ScoringCards { get; }

    public int Points { get; }
    public int Multiplier { get; }
    public int Total => Points * Multiplier;

    public ScoreResult(IHandCombination combination, IReadOnlyList<ICard> scoringCards, int points, int multiplier)
    {
        Combination = combination;
        ScoringCards = scoringCards;
        Points = points;
        Multiplier = multiplier;
    }
}
