using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Every poker hand (high card, pair, ...) implements this, so the evaluator works with all of them.
public interface IHandCombination
{
    HandType Type { get; }
    string Name { get; }

    int BasePoints { get; }
    int BaseMultiplier { get; }

    // True if the played cards contain this combination.
    bool Matches(IReadOnlyList<ICard> cards);

    // Only the cards that are part of the combination; empty if it is not there.
    IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards);
}
