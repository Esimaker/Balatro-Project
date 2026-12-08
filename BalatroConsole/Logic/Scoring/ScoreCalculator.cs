using BalatroConsole.Logic.Combinations;
using BalatroConsole.Models;
using BalatroConsole.Models.Cards;

namespace BalatroConsole.Logic.Scoring;

// Starts from the combination's base score and lets every scoring card change it via ICard.Apply.
public class ScoreCalculator
{
    public Score Calculate(IHandCombination combination, IReadOnlyList<ICard> scoringCards)
    {
        Score score = new(combination.BasePoints, combination.BaseMultiplier);

        foreach (ICard card in scoringCards)
        {
            score = card.Apply(score);
        }

        return score;
    }
}
