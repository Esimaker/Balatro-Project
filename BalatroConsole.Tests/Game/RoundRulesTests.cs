using BalatroConsole.Logic;
using BalatroConsole.Models;
using BalatroConsole.Models.Cards;

namespace BalatroConsole.Tests.Game;

// The rules of a round: a target score, a limited number of hands and discards, winning and losing.
public class RoundRulesTests
{
    // No real hand reaches this, so a round with this target can only be lost.
    private const int Unreachable = int.MaxValue;

    private static Round CreateRound(
        int targetScore = Round.DefaultTargetScore,
        int hands = Round.DefaultHands,
        int discards = Round.DefaultDiscards)
    {
        Deck deck = new(new Random(7));
        deck.Shuffle();
        return new Round(deck, targetScore: targetScore, hands: hands, discards: discards);
    }

    private static void SelectFirstCards(Round round, int count)
    {
        for (int i = 0; i < count; i++)
            round.Hand.Select(i);
    }

    [Fact]
    public void NewRound_UsesTheDefaultRules()
    {
        Deck deck = new(new Random(7));

        Round round = new(deck);

        Assert.Equal(300, round.TargetScore);
        Assert.Equal(4, round.HandsLeft);
        Assert.Equal(3, round.DiscardsLeft);
        Assert.Equal(44, round.CardsInDeck);
        Assert.Empty(round.DiscardPile);
        Assert.False(round.IsOver);
    }

    [Fact]
    public void PlayHand_UsesUpOneHand()
    {
        Round round = CreateRound(targetScore: Unreachable);
        SelectFirstCards(round, 1);

        round.PlayHand();

        Assert.Equal(3, round.HandsLeft);
        Assert.Equal(3, round.DiscardsLeft);
    }

    [Fact]
    public void Discard_MovesTheSelectedCardsToTheDiscardPile_AndRefillsTheHand()
    {
        Round round = CreateRound();
        SelectFirstCards(round, 3);
        List<ICard> selected = round.Hand.SelectedCards.ToList();

        round.Discard();

        Assert.Equal(selected, round.DiscardPile);
        Assert.All(selected, card => Assert.DoesNotContain(card, round.Hand.Cards));
        Assert.Equal(8, round.Hand.Count);
        Assert.Equal(41, round.CardsInDeck);
        Assert.Equal(2, round.DiscardsLeft);
        Assert.Equal(4, round.HandsLeft);
        Assert.Equal(0, round.Score);
    }

    [Fact]
    public void Discard_WithNothingSelected_Throws_AndCostsNothing()
    {
        Round round = CreateRound();

        Assert.Throws<InvalidOperationException>(() => round.Discard());
        Assert.Equal(3, round.DiscardsLeft);
    }

    [Fact]
    public void Discard_WithNoDiscardsLeft_Throws_AndKeepsTheHand()
    {
        Round round = CreateRound(discards: 0);
        SelectFirstCards(round, 2);
        List<ICard> before = round.Hand.Cards.ToList();

        Assert.Throws<InvalidOperationException>(() => round.Discard());
        Assert.Equal(before, round.Hand.Cards);
    }

    [Fact]
    public void ReachingTheTargetScore_WinsTheRound_EvenWithHandsLeft()
    {
        Round round = CreateRound(targetScore: 1);
        SelectFirstCards(round, 1);

        round.PlayHand();

        Assert.True(round.IsWon);
        Assert.False(round.IsLost);
        Assert.True(round.IsOver);
        Assert.Equal(3, round.HandsLeft);
    }

    [Fact]
    public void ReachingTheTargetWithTheLastHand_IsAWin()
    {
        Round round = CreateRound(targetScore: 1, hands: 1);
        SelectFirstCards(round, 1);

        round.PlayHand();

        Assert.True(round.IsWon);
        Assert.False(round.IsLost);
    }

    [Fact]
    public void UsingTheLastHandBelowTheTarget_LosesTheRound()
    {
        Round round = CreateRound(targetScore: Unreachable, hands: 1);
        SelectFirstCards(round, 5);

        round.PlayHand();

        Assert.True(round.IsLost);
        Assert.False(round.IsWon);
        Assert.True(round.IsOver);
    }

    [Fact]
    public void RunningOutOfCards_LosesTheRound()
    {
        Round round = CreateRound(targetScore: Unreachable, discards: 100);

        while (round.Hand.Count > 0)
        {
            SelectFirstCards(round, Math.Min(5, round.Hand.Count));
            round.Discard();
        }

        Assert.True(round.IsLost);
        Assert.Equal(52, round.DiscardPile.Count);
    }

    [Fact]
    public void AfterTheRoundIsOver_PlayingAndDiscardingThrow()
    {
        Round round = CreateRound(targetScore: 1);
        SelectFirstCards(round, 1);
        round.PlayHand();
        SelectFirstCards(round, 1);

        Assert.Throws<InvalidOperationException>(() => round.PlayHand());
        Assert.Throws<InvalidOperationException>(() => round.Discard());
        Assert.Equal(3, round.HandsLeft);
        Assert.Equal(3, round.DiscardsLeft);
    }

    [Theory]
    [InlineData(0, 4, 3)]
    [InlineData(300, 0, 3)]
    [InlineData(300, 4, -1)]
    public void NewRound_WithImpossibleRules_Throws(int targetScore, int hands, int discards)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateRound(targetScore, hands, discards));
    }
}
