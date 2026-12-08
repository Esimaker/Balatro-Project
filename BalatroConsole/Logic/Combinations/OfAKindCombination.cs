using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Shared code for "N cards of the same rank". A child class only sets N and its score.
public abstract class OfAKindCombination : IHandCombination
{
    public abstract HandType Type { get; }
    public abstract string Name { get; }
    public abstract int BasePoints { get; }
    public abstract int BaseMultiplier { get; }

    protected abstract int RequiredCount { get; }

    public bool Matches(IReadOnlyList<ICard> cards) => FindBestGroup(cards) != null;

    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards)
    {
        IGrouping<Rank, ICard>? group = FindBestGroup(cards);
        if (group == null)
            return new List<ICard>();

        return group.ToList();
    }

    // Exactly RequiredCount cards (7 7 7 is not a Pair). If several ranks match, the highest wins.
    private IGrouping<Rank, ICard>? FindBestGroup(IReadOnlyList<ICard> cards) =>
        cards.GroupBy(card => card.Rank)
             .Where(group => group.Count() == RequiredCount)
             .OrderByDescending(group => group.Key)
             .FirstOrDefault();
}
