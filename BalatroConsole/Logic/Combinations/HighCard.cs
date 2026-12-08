using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// The fallback when nothing better matches: only the highest card scores.
public class HighCard : IHandCombination
{
    public HandType Type => HandType.HighCard;
    public string Name => "High Card";
    public int BasePoints => 5;
    public int BaseMultiplier => 1;

    public bool Matches(IReadOnlyList<ICard> cards) => cards.Count > 0;

    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards)
    {
        if (cards.Count == 0)
            return new List<ICard>();

        ICard highest = cards.MaxBy(card => card.Rank)!;
        return new List<ICard> { highest };
    }
}
