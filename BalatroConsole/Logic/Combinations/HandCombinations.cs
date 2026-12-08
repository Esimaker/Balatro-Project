namespace BalatroConsole.Logic.Combinations;

// The list of all combinations in the game. A new combination is added here and in HandType.
public static class HandCombinations
{
    public static List<IHandCombination> CreateAll() => new()
    {
        new HighCard(),
        new Pair(),
        new TwoPair(),
        new ThreeOfAKind(),
        new Straight(),
        new Flush(),
        new FullHouse(),
        new FourOfAKind()
    };
}
