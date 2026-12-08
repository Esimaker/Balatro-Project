using BalatroConsole.Models.Cards;
using BalatroConsole.Models;

namespace BalatroConsole.Tests.Game;

public class DeckTests
{
    [Fact]
    public void NewDeck_Has52UniqueCards()
    {
        // Arrange
        Deck deck = new();

        // Act
        int uniqueCount = deck.Cards.Select(c => (c.Rank, c.Suit)).Distinct().Count();

        // Assert
        Assert.Equal(52, deck.Cards.Count);
        Assert.Equal(52, uniqueCount);
    }

    [Fact]
    public void Draw5_LeavesHandWith5AndDeckWith47()
    {
        Deck deck = new();

        List<ICard> hand = deck.Draw(5);

        Assert.Equal(5, hand.Count);
        Assert.Equal(47, deck.Cards.Count);
        Assert.Equal(5, deck.DrawnCards.Count);
    }

    [Fact]
    public void Draw8_Leaves44_AndDrawnAndRemainingCardsDoNotOverlap()
    {
        Deck deck = new(new Random(1));
        deck.Shuffle();

        List<ICard> drawn = deck.Draw(8);

        Assert.Equal(8, drawn.Count);
        Assert.Equal(44, deck.Cards.Count);
        Assert.Empty(drawn.Intersect(deck.Cards));
        Assert.Equal(52, drawn.Concat(deck.Cards).Distinct().Count());   // nothing lost, nothing doubled
    }

    [Fact]
    public void Draw_TakesCardsFromTheTop_InOrder()
    {
        Deck deck = new();
        ICard first = deck.Cards[0];
        ICard second = deck.Cards[1];

        List<ICard> drawn = deck.Draw(2);

        Assert.Same(first, drawn[0]);
        Assert.Same(second, drawn[1]);
        Assert.DoesNotContain(first, deck.Cards);
    }

    [Fact]
    public void Draw_MoreThanRemaining_ThrowsAndLeavesTheDeckUntouched()
    {
        Deck deck = new();
        deck.Draw(50);

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => deck.Draw(3));

        Assert.Contains("only 2", ex.Message);
        Assert.Equal(2, deck.Cards.Count);
    }

    [Fact]
    public void Draw_ExactlyTheRemainingCards_EmptiesTheDeck()
    {
        Deck deck = new();

        deck.Draw(52);

        Assert.Empty(deck.Cards);
    }

    [Fact]
    public void Draw_ANegativeNumber_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Deck().Draw(-1));
    }

    [Fact]
    public void Shuffle_ChangesOrder_ButKeepsSameCards()
    {
        // A fixed seed makes this test deterministic instead of "probably passes".
        Deck deck = new(new Random(42));
        List<ICard> before = deck.Cards.ToList();

        deck.Shuffle();

        Assert.NotEqual(before, deck.Cards);
        Assert.Equal(before.ToHashSet(), deck.Cards.ToHashSet());
    }

    [Fact]
    public void Deck_WithTheSameSeed_ShufflesInTheSameOrder()
    {
        Deck first = new(new Random(77));
        Deck second = new(new Random(77));

        first.Shuffle();
        second.Shuffle();

        Assert.Equal(first.Cards.Select(c => c.ToString()), second.Cards.Select(c => c.ToString()));
    }

    [Fact]
    public void Deck_WithDifferentSeeds_ShufflesDifferently()
    {
        Deck first = new(new Random(1));
        Deck second = new(new Random(2));

        first.Shuffle();
        second.Shuffle();

        Assert.NotEqual(first.Cards.Select(c => c.ToString()), second.Cards.Select(c => c.ToString()));
    }

    [Fact]
    public void Deck_AfterShuffleAndDraws_StillHas52DifferentCards()
    {
        Deck deck = new(new Random(8));
        deck.Shuffle();
        List<ICard> drawn = deck.Draw(10);
        deck.Shuffle();

        List<ICard> all = drawn.Concat(deck.Cards).ToList();

        Assert.Equal(52, all.Select(c => (c.Rank, c.Suit)).Distinct().Count());
        Assert.Equal(10, deck.DrawnCards.Count);
    }

    [Fact]
    public void Deck_HasThirteenCardsOfEverySuit_AndFourOfEveryRank()
    {
        Deck deck = new();

        foreach (Suit suit in Enum.GetValues<Suit>())
            Assert.Equal(13, deck.Cards.Count(c => c.Suit == suit));
        foreach (Rank rank in Enum.GetValues<Rank>())
            Assert.Equal(4, deck.Cards.Count(c => c.Rank == rank));
    }

    [Fact]
    public void Deck_DrawZero_ReturnsNothingAndChangesNothing()
    {
        Deck deck = new();

        List<ICard> drawn = deck.Draw(0);

        Assert.Empty(drawn);
        Assert.Equal(52, deck.Cards.Count);
    }
}
