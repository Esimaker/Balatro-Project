using System.Text;
using BalatroConsole.Logic;
using BalatroConsole.Models;
using BalatroConsole.UI;

Console.OutputEncoding = Encoding.UTF8;   // needed for the suit symbols

Deck deck = new(bonusCardCount: 5, glassCardCount: 5);   // bonus cards are marked with + (5♣+), glass cards with * (5♣*)
deck.Shuffle();

Round round = new(deck);
ViewModel viewModel = new(round);
viewModel.Run();
