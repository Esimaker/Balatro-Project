namespace BalatroConsole.Models;

// Points and multiplier together. It can't be changed: AddPoints and MultiplyBy return a new Score.
public record Score(int Points, int Multiplier)
{
    public int Total => Points * Multiplier;

    public Score AddPoints(int extraPoints) => this with { Points = Points + extraPoints };

    public Score MultiplyBy(int factor) => this with { Multiplier = Multiplier * factor };
}
