using BalatroConsole.Logic;
using BalatroConsole.Models;

namespace BalatroConsole.UI;

// One card as it is shown on screen.
public record CardItem(string Name, bool IsSelected);

// Sits between the model (the Round) and the console. It keeps a copy of what has to be shown,
// prints it, reads what the player types and passes the choices on to the Round.
// The game rules are not here: those stay in the Round and the classes it uses.
public class ViewModel
{
    private readonly Round _round;
    private bool _hasQuit;

    // The data for the screen, filled by RetrieveData.
    public IReadOnlyList<CardItem> Cards { get; private set; } = new List<CardItem>();
    public int Score { get; private set; }
    public int TargetScore { get; private set; }
    public int HandsLeft { get; private set; }
    public int DiscardsLeft { get; private set; }
    public int CardsInDeck { get; private set; }
    public bool IsWon { get; private set; }
    public bool IsGameOver { get; private set; }

    // UI data the model does not need to know about: feedback on the last thing the player did.
    public string Message { get; private set; } = "";

    public ViewModel(Round round)
    {
        _round = round;
        RetrieveData();
    }

    // Copies everything the screen needs from the model into the properties.
    public void RetrieveData()
    {
        Cards = _round.Hand.Cards
            .Select((card, index) => new CardItem(card.ToString()!, _round.Hand.IsSelected(index)))
            .ToList();
        Score = _round.Score;
        TargetScore = _round.TargetScore;
        HandsLeft = _round.HandsLeft;
        DiscardsLeft = _round.DiscardsLeft;
        CardsInDeck = _round.CardsInDeck;
        IsWon = _round.IsWon;
        IsGameOver = _hasQuit || _round.IsOver;
    }

    // ----- Actions: one method for everything the player can choose -----

    // Selects the card, or deselects it if it was already selected.
    // 'number' is the number shown on screen, so it starts at 1. Returns false if nothing changed.
    public bool SelectCard(int number)
    {
        int index = number - 1;
        if (index < 0 || index >= _round.Hand.Count)
        {
            Message = $"There is no card {number}.";
            return false;
        }

        bool changed = _round.Hand.IsSelected(index)
            ? _round.Hand.Deselect(index)
            : _round.Hand.Select(index);

        Message = changed ? "" : $"You can select at most {Hand.MaxSelected} cards.";
        RetrieveData();
        return changed;
    }

    public void PlayHand()
    {
        if (!CanUseSelection()) return;

        ScoreResult result = _round.PlayHand();
        Message = $"{result.Combination.Name}: {result.Points} points x {result.Multiplier} mult = {result.Total}" +
                  $" (scored: {string.Join(", ", result.ScoringCards)})";
        RetrieveData();
    }

    public void Discard()
    {
        if (!CanUseSelection()) return;

        if (_round.DiscardsLeft == 0)
        {
            Message = "No discards left.";
            return;
        }

        int count = _round.Hand.SelectedCards.Count;
        _round.Discard();
        Message = $"Discarded {count} card(s).";
        RetrieveData();
    }

    public void Quit()
    {
        _hasQuit = true;
        Message = "You stopped the game.";
        RetrieveData();
    }

    // The Round throws when it is asked to do something that is not allowed.
    // Checking here first turns that into a message, so the player can just try again.
    private bool CanUseSelection()
    {
        if (_round.IsOver)
        {
            Message = "The round is over.";
            return false;
        }

        if (_round.Hand.SelectedCards.Count == 0)
        {
            Message = "Select at least one card first.";
            return false;
        }

        return true;
    }

    // ----- Console: showing the game and reading the keyboard -----

    // Repeats until the game is over: show the screen, then handle what the player types.
    public void Run()
    {
        while (!IsGameOver)
        {
            Render();
            HandleUserInput();
        }

        Render();   // show how it ended
    }

    public void Render()
    {
        // Clearing is not possible when the output goes to a file or another program.
        if (!Console.IsOutputRedirected)
            Console.Clear();

        Console.WriteLine($"Score: {Score} / {TargetScore}");
        Console.WriteLine($"Hands left: {HandsLeft}   Discards left: {DiscardsLeft}   Cards in deck: {CardsInDeck}");
        Console.WriteLine();

        // A selected card is shown between [ ].
        for (int i = 0; i < Cards.Count; i++)
        {
            CardItem card = Cards[i];
            string shown = card.IsSelected ? $"[{card.Name}]" : $" {card.Name} ";
            Console.Write($"{i + 1}:{shown}  ");
        }
        Console.WriteLine();
        Console.WriteLine();

        if (Message != "")
            Console.WriteLine(Message);

        if (IsGameOver)
        {
            if (!_hasQuit)
                Console.WriteLine(IsWon ? "You reached the target score. You win!" : "You did not reach the target score. You lose.");
        }
        else
        {
            Console.WriteLine("Card numbers (like 1,3,4) = select/deselect, p = play, d = discard, q = quit");
        }
    }

    public void HandleUserInput()
    {
        Console.Write("> ");
        ProcessInput(Console.ReadLine());
    }

    // Decides which action belongs to the typed text. Separate from HandleUserInput,
    // so it can be tested without a keyboard.
    public void ProcessInput(string? input)
    {
        // null means there is no more input at all, so stop instead of looping forever.
        string command = input?.Trim().ToLowerInvariant() ?? "q";

        switch (command)
        {
            case "q":
                Quit();
                break;
            case "p":
                PlayHand();
                break;
            case "d":
                Discard();
                break;
            default:
                SelectCards(command);
                break;
        }
    }

    // Handles a list like "1,3,4". If any part is not a number, nothing is selected.
    private void SelectCards(string command)
    {
        List<int> numbers = new();
        foreach (string part in command.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(part, out int number))
            {
                numbers.Clear();
                break;
            }
            numbers.Add(number);
        }

        if (numbers.Count == 0)
        {
            Message = "Unknown command. Type card numbers, p, d or q.";
            return;
        }

        List<string> problems = new();
        foreach (int number in numbers.Distinct())
        {
            if (!SelectCard(number))
                problems.Add(Message);
        }
        Message = string.Join(" ", problems.Distinct());
    }
}
