namespace BalatroConsole.Logic.Combinations;

// Exactly three cards of the same rank, e.g. 9 9 9. The shared logic is in OfAKindCombination.
public class ThreeOfAKind : OfAKindCombination
{
    public override HandType Type => HandType.ThreeOfAKind;
    public override string Name => "Three of a Kind";
    public override int BasePoints => 30;
    public override int BaseMultiplier => 3;
    protected override int RequiredCount => 3;
}
