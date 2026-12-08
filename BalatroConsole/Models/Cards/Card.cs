namespace BalatroConsole.Models.Cards;

// A normal playing card. Rank and suit can't change after it is made.
public class Card : ICard
{
    public Rank Rank { get; }
    public Suit Suit { get; }

    public Card(Rank rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public virtual int Points => PointsOf(Rank);

    // A normal card only adds its points.
    public virtual Score Apply(Score current) => current.AddPoints(Points);

    public override string ToString() => SymbolOf(Rank, Suit);

    // Also used by GlassCard, so points and symbols are defined in one place.
    internal static int PointsOf(Rank rank) => rank switch
    {
        Rank.Jack or Rank.Queen or Rank.King => 10,
        Rank.Ace => 11,
        _ => (int)rank
    };

    internal static string SymbolOf(Rank rank, Suit suit) => $"{RankSymbol(rank)}{SuitSymbol(suit)}";

    private static string RankSymbol(Rank rank) => rank switch
    {
        Rank.Jack => "J",
        Rank.Queen => "Q",
        Rank.King => "K",
        Rank.Ace => "A",
        _ => ((int)rank).ToString()
    };

    private static string SuitSymbol(Suit suit) => suit switch
    {
        Suit.Hearts => "♥",
        Suit.Diamonds => "♦",
        Suit.Clubs => "♣",
        Suit.Spades => "♠",
        _ => "?"
    };
}
