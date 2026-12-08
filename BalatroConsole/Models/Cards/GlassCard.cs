namespace BalatroConsole.Models.Cards;

// Doubles the multiplier when it scores. Shown with a "*", e.g. 5♣*.
// It implements ICard directly instead of inheriting from Card.
public class GlassCard : ICard
{
    public const int MultiplierFactor = 2;

    public Rank Rank { get; }
    public Suit Suit { get; }

    public GlassCard(Rank rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public int Points => Card.PointsOf(Rank);

    public Score Apply(Score current) => current.AddPoints(Points).MultiplyBy(MultiplierFactor);

    public override string ToString() => Card.SymbolOf(Rank, Suit) + "*";
}
