using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Five cards of the same suit. A straight flush also counts as a Flush.
public class Flush : IHandCombination
{
    private const int RequiredCount = 5;

    public HandType Type => HandType.Flush;
    public string Name => "Flush";
    public int BasePoints => 40;
    public int BaseMultiplier => 4;

    public bool Matches(IReadOnlyList<ICard> cards) => FindSuitGroup(cards) != null;

    // The five highest cards of that suit.
    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards)
    {
        IGrouping<Suit, ICard>? group = FindSuitGroup(cards);
        if (group == null)
            return new List<ICard>();

        return group.OrderByDescending(card => card.Rank).Take(RequiredCount).ToList();
    }

    // If more than one suit qualifies, the suit with the highest card wins.
    private static IGrouping<Suit, ICard>? FindSuitGroup(IReadOnlyList<ICard> cards) =>
        cards.GroupBy(card => card.Suit)
             .Where(group => group.Count() >= RequiredCount)
             .OrderByDescending(group => group.Max(card => card.Rank))
             .FirstOrDefault();
}
