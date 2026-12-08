namespace BalatroConsole.Logic.Combinations;

// Exactly four cards of the same rank, e.g. 3 3 3 3. The shared logic is in OfAKindCombination.
public class FourOfAKind : OfAKindCombination
{
    public override HandType Type => HandType.FourOfAKind;
    public override string Name => "Four of a Kind";
    public override int BasePoints => 60;
    public override int BaseMultiplier => 7;
    protected override int RequiredCount => 4;
}
