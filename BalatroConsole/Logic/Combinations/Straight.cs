using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Combinations;

// Five ranks in a row, e.g. 5 6 7 8 9. The ace can be high (10 J Q K A) or low (A 2 3 4 5).
public class Straight : IHandCombination
{
    private const int RunLength = 5;
    private const int LowAceValue = 1;

    public HandType Type => HandType.Straight;
    public string Name => "Straight";
    public int BasePoints => 35;
    public int BaseMultiplier => 4;

    public bool Matches(IReadOnlyList<ICard> cards) => FindRun(cards).Count == RunLength;

    public IReadOnlyList<ICard> GetScoringCards(IReadOnlyList<ICard> cards) => FindRun(cards);

    private static List<ICard> FindRun(IReadOnlyList<ICard> cards)
    {
        // One card per rank; an ace is stored as both 14 and 1.
        Dictionary<int, ICard> cardByValue = new();
        foreach (ICard card in cards)
        {
            cardByValue.TryAdd((int)card.Rank, card);
            if (card.Rank == Rank.Ace)
                cardByValue.TryAdd(LowAceValue, card);
        }

        // Try the highest run first.
        for (int highest = (int)Rank.Ace; highest >= LowAceValue + RunLength - 1; highest--)
        {
            List<int> wanted = Enumerable.Range(highest - RunLength + 1, RunLength).ToList();
            if (wanted.All(cardByValue.ContainsKey))
                return wanted.Select(value => cardByValue[value]).ToList();
        }

        return new List<ICard>();
    }
}
