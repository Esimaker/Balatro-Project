using BalatroConsole.Logic.Combinations;
using BalatroConsole.Logic.Scoring;
using BalatroConsole.Models;

namespace BalatroConsole.Tests.Scoring;

public class ScoreTests
{
    [Fact]
    public void Total_IsPointsTimesMultiplier()
    {
        Assert.Equal(60, new Score(30, 2).Total);
    }

    [Fact]
    public void AddPoints_ReturnsANewScore_AndLeavesTheOldOneAlone()
    {
        Score original = new(10, 2);

        Score changed = original.AddPoints(5);

        Assert.Equal(new Score(15, 2), changed);
        Assert.Equal(new Score(10, 2), original);   // immutable
    }

    [Fact]
    public void MultiplyBy_ReturnsANewScore_AndLeavesThePointsAlone()
    {
        Score original = new(10, 2);

        Score changed = original.MultiplyBy(2);

        Assert.Equal(new Score(10, 4), changed);
        Assert.Equal(new Score(10, 2), original);
    }

    [Fact]
    public void TwoScoresWithTheSameValues_AreEqual()
    {
        Assert.Equal(new Score(5, 1), new Score(5, 1));
        Assert.NotEqual(new Score(5, 1), new Score(5, 2));
    }

    [Fact]
    public void ScoreResult_Total_IsPointsTimesMultiplier()
    {
        ScoreResult result = new(new Pair(), TestHands.Parse("KS KD"), 30, 2);

        Assert.Equal(60, result.Total);
        Assert.Equal("Pair", result.Combination.Name);
        Assert.Equal(2, result.ScoringCards.Count);
    }
}
