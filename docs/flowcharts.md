# Flowcharts

GitHub tekent deze diagrammen automatisch (Mermaid).

## 1. Hand validity check (een hand spelen)

Wat er gebeurt vanaf het selecteren van kaarten tot de score. Dit is hoe de code nu werkt
(`ViewModel.SelectCard`, `ViewModel.PlayHand`, `Round.PlayHand`, `HandEvaluator.Evaluate`).
Afleggen (`d`) doet dezelfde controles, maar kost een discard in plaats van een hand en scoort niet.

```mermaid
flowchart TD
    A([Speler typt een kaartnummer]) --> B{Bestaat de kaart<br/>in de hand?}
    B -- nee --> B1[Melding:<br/>die kaart bestaat niet]
    B -- ja --> C{Al geselecteerd?}
    C -- ja --> C1[Kaart wordt gedeselecteerd]
    C -- nee --> D{Al 5 kaarten<br/>geselecteerd?}
    D -- ja --> D1[Melding:<br/>maximaal 5 kaarten]
    D -- nee --> E[Kaart wordt geselecteerd]

    E --> F([Speler kiest: hand spelen])
    B1 --> F
    C1 --> F
    D1 --> F

    F --> G{Minstens 1 kaart<br/>geselecteerd?}
    G -- nee --> G1[/Melding:<br/>selecteer minstens een kaart/]
    G -- ja --> H[Geselecteerde kaarten uit de hand halen]
    H --> I[HandEvaluator zoekt de sterkste combinatie]
    I --> J[Score bij de ronde optellen,<br/>1 hand minder]
    J --> K{Staan er nog kaarten<br/>in het deck?}
    K -- ja --> L[Hand aanvullen tot 8 kaarten]
    K -- nee --> M[Hand blijft kleiner]
    L --> O{Doelscore gehaald?}
    M --> O
    O -- ja --> P([Gewonnen])
    O -- nee --> Q{Geen hands of<br/>kaarten meer?}
    Q -- ja --> R([Verloren])
    Q -- nee --> N([Volgende zet])
```

## 2. Scoring met speciale kaarten

Dit is hoe `ScoreCalculator` werkt. Het enige wat de calculator van een kaart weet is `ICard.Apply(Score)`:
de kaart krijgt de huidige score en geeft een nieuwe terug. Het breken van een GlassCard is een could-have en
is **niet gebouwd** (de stippellijn).

```mermaid
flowchart TD
    A([Gespeelde kaarten]) --> B[Zoek de sterkste combinatie<br/>van sterk naar zwak]
    B --> C[Welke kaarten zitten in de combinatie?<br/>Alleen die scoren]
    C --> D[Score = basispunten van de combinatie<br/>en basismultiplier]
    D --> E{Volgende scorende kaart?}
    E -- ja --> F[score = kaart.Apply score]
    F --> F1[Card: punten erbij<br/>BonusCard: punten + 10 erbij<br/>GlassCard: punten erbij en multiplier x2]
    F1 --> E
    F -.-> G[Could-have: GlassCard breekt met een kans]
    E -- nee --> H[Totaal = punten x multiplier]
    H --> I[Totaal bij de score van de ronde optellen]
    I --> J([ScoreResult naar de UI])
```

Zo wordt gescoord: `(basispunten + kaartpunten) x multiplier`, waarbij een GlassCard de multiplier verdubbelt.
