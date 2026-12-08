using BalatroConsole.Logic;
using BalatroConsole.Models;
using BalatroConsole.UI;

namespace BalatroConsole.Tests.UI;

// The ViewModel is tested through its actions: no console and no Run loop needed.
public class ViewModelTests
{
    private static ViewModel CreateViewModel(
        out Round round,
        int targetScore = int.MaxValue,
        int hands = Round.DefaultHands,
        int discards = Round.DefaultDiscards)
    {
        Deck deck = new(new Random(7));
        deck.Shuffle();
        round = new Round(deck, targetScore: targetScore, hands: hands, discards: discards);
        return new ViewModel(round);
    }

    // The numbers (starting at 1, like on screen) of the cards that are shown as selected.
    private static List<int> SelectedNumbers(ViewModel viewModel) =>
        Enumerable.Range(1, viewModel.Cards.Count)
            .Where(number => viewModel.Cards[number - 1].IsSelected)
            .ToList();

    [Fact]
    public void NewViewModel_ShowsTheStartOfTheRound()
    {
        ViewModel viewModel = CreateViewModel(out Round round, targetScore: 300);

        Assert.Equal(round.Hand.Cards.Select(c => c.ToString()), viewModel.Cards.Select(c => c.Name));
        Assert.Empty(SelectedNumbers(viewModel));
        Assert.Equal(0, viewModel.Score);
        Assert.Equal(300, viewModel.TargetScore);
        Assert.Equal(4, viewModel.HandsLeft);
        Assert.Equal(3, viewModel.DiscardsLeft);
        Assert.Equal(44, viewModel.CardsInDeck);
        Assert.False(viewModel.IsGameOver);
    }

    [Fact]
    public void SelectCard_SelectsTheCardWithThatNumber()
    {
        ViewModel viewModel = CreateViewModel(out Round round);

        viewModel.SelectCard(1);

        Assert.Equal(new[] { 1 }, SelectedNumbers(viewModel));
        Assert.True(round.Hand.IsSelected(0));
    }

    [Fact]
    public void SelectCard_Twice_DeselectsTheCardAgain()
    {
        ViewModel viewModel = CreateViewModel(out Round round);
        viewModel.SelectCard(2);
        Assert.Equal(new[] { 2 }, SelectedNumbers(viewModel));

        viewModel.SelectCard(2);

        Assert.Empty(SelectedNumbers(viewModel));
        Assert.Empty(round.Hand.SelectedCards);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(-1)]
    public void SelectCard_WithANumberThatDoesNotExist_ShowsAMessage(int number)
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.SelectCard(number);

        Assert.Equal($"There is no card {number}.", viewModel.Message);
        Assert.Empty(SelectedNumbers(viewModel));
    }

    [Fact]
    public void SelectCard_ASixthCard_ShowsAMessage()
    {
        ViewModel viewModel = CreateViewModel(out _);
        for (int number = 1; number <= 5; number++) viewModel.SelectCard(number);

        viewModel.SelectCard(6);

        Assert.Equal("You can select at most 5 cards.", viewModel.Message);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, SelectedNumbers(viewModel));
    }

    [Fact]
    public void PlayHand_UpdatesTheProperties_AndDescribesWhatScored()
    {
        ViewModel viewModel = CreateViewModel(out Round round);
        viewModel.SelectCard(1);

        viewModel.PlayHand();

        Assert.True(viewModel.Score > 0);
        Assert.Equal(round.Score, viewModel.Score);
        Assert.Equal(3, viewModel.HandsLeft);
        Assert.Equal(43, viewModel.CardsInDeck);
        Assert.Equal(round.Hand.Cards.Select(c => c.ToString()), viewModel.Cards.Select(c => c.Name));
        Assert.Empty(SelectedNumbers(viewModel));
        Assert.StartsWith("High Card:", viewModel.Message);
        Assert.Contains($"= {viewModel.Score}", viewModel.Message);
    }

    [Fact]
    public void PlayHand_WithNothingSelected_ShowsAMessage_AndKeepsTheHand()
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.PlayHand();

        Assert.Equal("Select at least one card first.", viewModel.Message);
        Assert.Equal(4, viewModel.HandsLeft);
    }

    [Fact]
    public void Discard_UpdatesTheProperties()
    {
        ViewModel viewModel = CreateViewModel(out _);
        viewModel.SelectCard(1);
        viewModel.SelectCard(2);

        viewModel.Discard();

        Assert.Equal(2, viewModel.DiscardsLeft);
        Assert.Equal(4, viewModel.HandsLeft);
        Assert.Equal(42, viewModel.CardsInDeck);
        Assert.Empty(SelectedNumbers(viewModel));
        Assert.Equal("Discarded 2 card(s).", viewModel.Message);
    }

    [Fact]
    public void Discard_WithNothingSelected_ShowsAMessage()
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.Discard();

        Assert.Equal("Select at least one card first.", viewModel.Message);
        Assert.Equal(3, viewModel.DiscardsLeft);
    }

    [Fact]
    public void Discard_WithNoDiscardsLeft_ShowsAMessage()
    {
        ViewModel viewModel = CreateViewModel(out _, discards: 0);
        viewModel.SelectCard(1);

        viewModel.Discard();

        Assert.Equal("No discards left.", viewModel.Message);
        Assert.Equal(44, viewModel.CardsInDeck);
    }

    [Theory]
    [InlineData("1,3,4")]
    [InlineData("1, 3, 4")]
    [InlineData("1 3 4")]
    public void ProcessInput_WithAListOfNumbers_SelectsThoseCards(string input)
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.ProcessInput(input);

        Assert.Equal(new[] { 1, 3, 4 }, SelectedNumbers(viewModel));
        Assert.Equal("", viewModel.Message);
    }

    [Fact]
    public void ProcessInput_WithTheSameNumberTwice_SelectsItOnce()
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.ProcessInput("2,2");

        Assert.Equal(new[] { 2 }, SelectedNumbers(viewModel));
    }

    [Fact]
    public void ProcessInput_WithOneWrongNumber_SelectsTheOthers_AndShowsAMessage()
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.ProcessInput("12,1");

        Assert.Equal(new[] { 1 }, SelectedNumbers(viewModel));
        Assert.Equal("There is no card 12.", viewModel.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(",")]
    [InlineData("x")]
    [InlineData("1,a")]
    [InlineData("99999999999999")]
    public void ProcessInput_WithNonsense_ShowsAMessage_AndChangesNothing(string input)
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.ProcessInput(input);

        Assert.StartsWith("Unknown command", viewModel.Message);
        Assert.Empty(SelectedNumbers(viewModel));
        Assert.False(viewModel.IsGameOver);
    }

    [Theory]
    [InlineData("p", 3, 3)]
    [InlineData("P", 3, 3)]
    [InlineData(" d ", 4, 2)]
    public void ProcessInput_WithPlayOrDiscard_RunsThatAction(string input, int handsLeft, int discardsLeft)
    {
        ViewModel viewModel = CreateViewModel(out _);
        viewModel.SelectCard(1);

        viewModel.ProcessInput(input);

        Assert.Equal(handsLeft, viewModel.HandsLeft);
        Assert.Equal(discardsLeft, viewModel.DiscardsLeft);
    }

    // null is what Console.ReadLine gives when there is no more input.
    [Theory]
    [InlineData("q")]
    [InlineData("Q")]
    [InlineData(null)]
    public void ProcessInput_WithQuit_EndsTheGame(string? input)
    {
        ViewModel viewModel = CreateViewModel(out _);

        viewModel.ProcessInput(input);

        Assert.True(viewModel.IsGameOver);
        Assert.False(viewModel.IsWon);
        Assert.Equal("You stopped the game.", viewModel.Message);
    }

    [Fact]
    public void ReachingTheTarget_EndsTheGameAsAWin()
    {
        ViewModel viewModel = CreateViewModel(out _, targetScore: 1);
        viewModel.SelectCard(1);

        viewModel.PlayHand();

        Assert.True(viewModel.IsGameOver);
        Assert.True(viewModel.IsWon);
    }

    [Fact]
    public void UsingTheLastHandBelowTheTarget_EndsTheGameWithoutAWin()
    {
        ViewModel viewModel = CreateViewModel(out _, hands: 1);
        viewModel.SelectCard(1);

        viewModel.PlayHand();

        Assert.True(viewModel.IsGameOver);
        Assert.False(viewModel.IsWon);
    }

    [Fact]
    public void ActionsAfterTheRoundIsOver_ShowAMessage_InsteadOfCrashing()
    {
        ViewModel viewModel = CreateViewModel(out _, targetScore: 1);
        viewModel.SelectCard(1);
        viewModel.PlayHand();
        viewModel.SelectCard(1);

        viewModel.PlayHand();
        Assert.Equal("The round is over.", viewModel.Message);

        viewModel.Discard();
        Assert.Equal("The round is over.", viewModel.Message);
    }
}
