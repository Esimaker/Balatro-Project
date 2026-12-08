namespace BalatroConsole.Logic.Combinations;

// Ordered from weakest to strongest: HandEvaluator uses this order to pick the best match.
public enum HandType
{
    HighCard,
    Pair,
    TwoPair,
    ThreeOfAKind,
    Straight,
    Flush,
    FullHouse,
    FourOfAKind
}
