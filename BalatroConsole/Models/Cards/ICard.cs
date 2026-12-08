namespace BalatroConsole.Models.Cards;

// Every kind of card implements this, so the rest of the game doesn't need to know which kind it is.
public interface ICard
{
    Rank Rank { get; }
    Suit Suit { get; }

    // 2-10 = face value, J/Q/K = 10, A = 11.
    int Points { get; }

    // Takes the current score and returns the score after this card has scored.
    Score Apply(Score current);
}
