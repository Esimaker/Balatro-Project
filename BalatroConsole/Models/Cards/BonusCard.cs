namespace BalatroConsole.Models.Cards;

// A normal card that is worth 10 extra points when it scores. Shown with a "+", e.g. 5♣+.
public class BonusCard : Card
{
    public const int ExtraPoints = 10;

    public BonusCard(Rank rank, Suit suit) : base(rank, suit)
    {
    }

    public override int Points => base.Points + ExtraPoints;

    public override string ToString() => base.ToString() + "+";
}
