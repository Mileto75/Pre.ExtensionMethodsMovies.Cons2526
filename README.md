# LINQ extension methods

In deze oefening zullen we LINQ uitbreiden door een paar extension methods te schrijven voor de `IEnumerable<int>` interface. Klassen die deze interface implementeren zullen we voor het gemak `collecties` noemen.
Maak een klasse IEnumerableIntExtensions aan in het Cons project in een folder Extension methods.

## De extension methods

Schrijf de volgende extension methods:

- `TakeMiddle` geeft het middenste element van een collectie int terug. Wanneer de collectie een even aantal elementen heeft, geeft de methode het element rechts van het midden terug.

```csharp
int[] numbersOddLength = new[] { 0, 8, 3 };
int[] numbersEvenLength = new[] { 2, 1, 4, 5 };

numbersOddLength.TakeMiddle(); //geeft 8 terug
numbersEvenLength.TakeMiddle(); //geeft 4 terug
```

- `TakeMiddles` geeft de middenste elementen van een collectie int terug. Wanneer de collectie een oneven aantal elementen heeft, geeft het een array terug met 1 element. Het element dat in het midden staat. Wanneer de collectie een even aantal elementen heeft, geeft het een array terug met 2 elementen. Het element rechts en links van het midden.

```csharp
int[] numbersOddLength = new[] { 0, 8, 3 };
int[] numbersEvenLength = new[] { 2, 1, 4, 5 };

numbersOddLength.TakeMiddles(); //geeft { 8 } terug
numbersEvenLength.TakeMiddles(); //geeft { 1, 4 } terug
```

- `Median` berekent de mediaan van een collectie van `ints`. Een uitleg over hoe je de mediaan van een reeks kan berekenen vind je hier:

 [https://www.mrchadd.nl/academy/vakken/wiskunde/mediaan-modus-gemiddelde-berekenen](https://www.mrchadd.nl/academy/vakken/wiskunde/mediaan-modus-gemiddelde-berekenen)

 ```csharp
 int[] numbersOddLength = new[] { 0, 8, 3 };
int[] numbersEvenLength = new[] { 2, 1, 4, 5 };

numbersOddLength.Median(); // 3
numbersEvenLength.Median(); // 3
 ```

 - `None` is een methode die een boolean teruggeeft en goed lijkt op wat `All` en `Any` doen. `None` geeft `true` terug als geen enkel element van de collectie aan de voorwaarde voldoet en `false` van zodra er 1 element aan de voorwaarde voldoet.

 ```csharp
int[] numbersOddLength = new[] { 0, 8, 3 };
int[] numbersEvenLength = new[] { 2, 1, 4, 5 };

numbersOddLength.None(6); // False
numbersEvenLength.None(6); // True
```


Test je extension methods in de Program.cs.

## Extension methods op movies
Schrijf onderstaande extension methods voor Movie(s)
- Een extension method die de gemiddelde boxoffice retourneert van een lijst van movies op basis van genre.
- Een extension method die een movie object omzet naar een object van de klasse MovieInfoModel.
- Een extension method die een lijst van movies omzet naar een lijst van objecten van de klasse MovieInfoModel.
