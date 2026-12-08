# Balatro Clone (C#)

Een Balatro-achtige kaartgame in C# (console, xUnit-tests). Je krijgt 8 kaarten, speelt er 1 tot 5
en krijgt punten volgens de pokercombinatie die je speelt.

Je wint de ronde als je **300 punten** haalt met **4 hands**. Daarnaast mag je **3 keer** kaarten
afleggen (discard) om nieuwe te trekken. Afgelegde kaarten scoren niet.

## Draaien

.NET 10 SDK nodig. Open `BalatroConsole.slnx` in Visual Studio, of:

```
dotnet run --project BalatroConsole
dotnet test
```

Besturing:

| Invoer | Wat het doet |
|---|---|
| kaartnummers, bijv. `1,3,4` | kaarten selecteren of deselecteren (geselecteerd = `[ ]`) |
| `p` | geselecteerde kaarten spelen |
| `d` | geselecteerde kaarten afleggen |
| `q` | stoppen |

De console-UI is opgebouwd met MVVM: `UI/ViewModel.cs` toont het spel en verwerkt de invoer, de
spelregels staan in `Models` (met de kaarten in `Models/Cards`) en `Logic` (met `Combinations` en
`Scoring`). De tests staan in dezelfde soort mappen.

## Scoreregels

Score = `(basispunten + kaartpunten) x multiplier`. Alleen de kaarten die in de combinatie zitten
tellen mee, de andere gespeelde kaarten niet. Er wordt maar een combinatie gescoord: de sterkste.

Kaartpunten: 2 tot 10 = het getal, J / Q / K = 10, Aas = 11.
Een **BonusCard** (in de console gemarkeerd met een `+`, bijv. `5♣+`) is 10 punten meer waard als hij scoort.
Een **GlassCard** (gemarkeerd met een `*`, bijv. `5♣*`) verdubbelt de multiplier als hij scoort (x2, twee
glass cards geven x4). Het breken van een glass card is een could-have en zit er nog niet in.

| Combinatie | Basispunten | Multiplier |
|---|---|---|
| High card (alleen de hoogste kaart scoort) | 5 | x1 |
| Pair | 10 | x2 |
| Two pair | 20 | x2 |
| Three of a kind | 30 | x3 |
| Straight (Aas hoog of laag) | 35 | x4 |
| Flush (een straight flush telt als Flush) | 40 | x4 |
| Full House | 50 | x4 |
| Four of a kind | 60 | x7 |

Voorbeeld: `K K 3 7 9` is een Pair. Alleen de twee koningen scoren: `(10 + 10 + 10) x 2 = 60`.

## Gekozen uitbreidingen

Should-haves gedaan: Two pair, Four of a kind, Straight, Flush (en ook Full House).

Gepland (staan op het Trello-bord): Wildcard, MultCard, ChanceCard, Steelcard, stickers via het
Decorator-patroon en een Windows Forms-interface.

Must-haves gedaan: BonusCard, GlassCard (via `ICard` en de klasse `Score`) en de MVVM-console-UI.

De flowcharts staan in [docs](docs).
