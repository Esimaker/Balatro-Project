using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Two pairs of different ranks, e.g. K K 3 3.
public class TwoPair : IHandCombination
{
    public HandType Type => HandType.TwoPair;
    public string Name => "Two Pair";
    public int BasePoints => 20;
    public int BaseMultiplier => 2;

    public bool Matches(IReadOnlyList<ICard> cards) => FindPairs(cards).Count == 2;

    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards)
    {
        List<List<ICard>> pairs = FindPairs(cards);
        if (pairs.Count < 2)
            return new List<ICard>();

        return pairs.SelectMany(pair => pair).ToList();
    }

    // The two highest pairs of exactly 2 cards (K K K 4 4 is a Full House, not Two Pair).
    private static List<List<ICard>> FindPairs(IReadOnlyList<ICard> cards) =>
        cards.GroupBy(card => card.Rank)
             .Where(group => group.Count() == 2)
             .OrderByDescending(group => group.Key)
             .Take(2)
             .Select(group => group.ToList())
             .ToList();
}
