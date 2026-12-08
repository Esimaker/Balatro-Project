using BalatroConsole.Logic;
using BalatroConsole.Logic.Combinations;
using BalatroConsole.Logic.Scoring;
using BalatroConsole.Models;
using BalatroConsole.Models.Cards;

namespace BalatroConsole.Tests.Game;

// Tests that several classes work together: Deck, Hand, Round and HandEvaluator.
public class GameFlowTests
{
    [Fact]
    public void PlayingAWholeDeck_UsesEveryCardExactlyOnce_AndTheScoresAddUp()
    {
        // Play 5 cards at a time until the hand is empty. Every card must be played once, none lost.
        Deck deck = new(new Random(2026));
        deck.Shuffle();
        Round round = new(deck, targetScore: int.MaxValue, hands: 100);   // no limits: play the whole deck
        HashSet<ICard> played = new();
        int sumOfResults = 0;

        while (round.Hand.Count > 0)
        {
            int toSelect = Math.Min(5, round.Hand.Count);
            for (int i = 0; i < toSelect; i++)
                round.Hand.Select(i);
            List<ICard> selected = round.Hand.SelectedCards.ToList();

            ScoreResult result = round.PlayHand();

            sumOfResults += result.Total;
            foreach (ICard card in selected)
                Assert.True(played.Add(card), $"{card} was played twice");
            Assert.Equal(52, played.Count + round.Hand.Count + deck.Cards.Count);   // no card lost or doubled
            Assert.True(round.Hand.Count <= Round.HandSize);
        }

        Assert.Equal(52, played.Count);
        Assert.Empty(deck.Cards);
        Assert.Equal(sumOfResults, round.Score);
        Assert.True(round.Score > 0);
    }

    [Fact]
    public void TwoRoundsWithTheSameSeed_PlayExactlyTheSame()
    {
        int ScoreOf(int seed)
        {
            Deck deck = new(new Random(seed));
            deck.Shuffle();
            Round round = new(deck, targetScore: int.MaxValue);
            for (int play = 0; play < 4; play++)
            {
                for (int i = 0; i < 5; i++) round.Hand.Select(i);
                round.PlayHand();
            }
            return round.Score;
        }

        Assert.Equal(ScoreOf(123), ScoreOf(123));
    }

    [Fact]
    public void Round_AcceptsACustomEvaluator()
    {
        // The evaluator is injected, so a round can score with only some combinations.
        HandEvaluator onlyHighCard = new(new List<IHandCombination> { new HighCard() });
        Deck deck = new(new Random(1));
        deck.Shuffle();
        Round round = new(deck, onlyHighCard);
        round.Hand.Select(0);
        round.Hand.Select(1);

        ScoreResult result = round.PlayHand();

        Assert.Equal(HandType.HighCard, result.Combination.Type);
    }
}
