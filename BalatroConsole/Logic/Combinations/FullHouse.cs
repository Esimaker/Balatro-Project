using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Three cards of one rank plus two of another, e.g. K K K 4 4.
public class FullHouse : IHandCombination
{
    public HandType Type => HandType.FullHouse;
    public string Name => "Full House";
    public int BasePoints => 50;
    public int BaseMultiplier => 4;

    public bool Matches(IReadOnlyList<ICard> cards) =>
        FindGroup(cards, 3) != null && FindGroup(cards, 2) != null;

    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards)
    {
        IGrouping<Rank, ICard>? three = FindGroup(cards, 3);
        IGrouping<Rank, ICard>? pair = FindGroup(cards, 2);
        if (three == null || pair == null)
            return new List<ICard>();

        return three.Concat(pair).ToList();
    }

    // The highest rank that has exactly 'count' cards.
    private static IGrouping<Rank, ICard>? FindGroup(IReadOnlyList<ICard> cards, int count) =>
        cards.GroupBy(card => card.Rank)
             .Where(group => group.Count() == count)
             .OrderByDescending(group => group.Key)
             .FirstOrDefault();
}
