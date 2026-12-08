namespace BalatroConsole.Logic.Combinations;

// Exactly two cards of the same rank, e.g. K K. The shared logic is in OfAKindCombination.
public class Pair : OfAKindCombination
{
    public override HandType Type => HandType.Pair;
    public override string Name => "Pair";
    public override int BasePoints => 10;
    public override int BaseMultiplier => 2;
    protected override int RequiredCount => 2;
}
