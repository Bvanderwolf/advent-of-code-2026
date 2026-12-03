# Advent of Code 2026 — C#

Mijn werkplek voor Advent of Code 2026. Ik schrijf de puzzeloplossingen en tests zelf.

AI is alleen gebruikt voor de projectinrichting. De puzzeloplossingen en inhoudelijke tests schrijf ik zelf.

## Starten

Gebruik een .NET 10 SDK die past bij `global.json` en start vanuit de projectmap:

```sh
dotnet run
```

Het menu toont de aangemaakte dagen. Kies een dagnummer en daarna **Uitvoeren** of **Tests draaien**. Met **B** ga je terug en met **Q** sluit je het hoofdmenu af.

Kies **N** om een dag van **1 t/m 24** toe te voegen. Bestaande dagmappen worden niet overschreven. De nieuwe dag verschijnt meteen in het menu en wordt met zijn testproject aan de solution toegevoegd.

## Indeling per dag

Bijvoorbeeld voor dag 1:

```text
Days/Day01/
  Day01.cs
  Day01.csproj
  Input.txt
  Notes.md
  Tests/
    Day01.Tests.csproj
```

`Day01.cs` bevat een lege publieke `Start(string input)`-functie. Het entrypoint `Main()` leest `Input.txt` volledig in en geeft de tekst onbewerkt door: spaties, lege regels en regeleinden blijven behouden. Vul je puzzelinput in `Days/Day01/Input.txt` in. Het bestand wordt bij het bouwen naar de uitvoermap gekopieerd, zodat ook rechtstreeks starten vanuit een andere werkmap werkt.

Iedere nieuwe dag krijgt een leeg `Input.txt` en een `Notes.md` voor je notities. Inputbestanden staan buiten versiebeheer; maak ze na een nieuwe checkout zelf opnieuw aan. Notities kunnen wel worden gecommit.

Begin met je eigen code in `Start(string input)`. Plaats zelf je xUnit-testbestanden in `Tests/`; het testproject verwijst al naar het dagproject en importeert `Xunit`. Vanuit tests kun je zelf een inputstring aan `Start` doorgeven.

Zonder eigen tests meldt de testrunner dat er geen tests zijn gevonden. Bij de eerste testuitvoering is internet nodig om de NuGet-pakketten op te halen.

Elke uitvoering vanuit het menu bouwt het gekozen project opnieuw indien nodig. Dagen zijn aparte projecten, zodat een compileerfout in een andere dag het menu en de gekozen dag niet blokkeert. De werkmap is altijd de repositoryroot; relatieve paden naar `Inputs/` blijven zo bruikbaar. Persoonlijke invoer in `Inputs/` staat buiten versiebeheer.

Je kunt een dag of zijn tests ook rechtstreeks starten:

```sh
dotnet run --project Days/Day01/Day01.csproj
dotnet test Days/Day01/Tests/Day01.Tests.csproj
```

`Cli/` bevat het menu en de projectinrichting; `AdventOfCode2026.slnx` opent alle aangemaakte projecten in je IDE.
