# Advent of Code 2026 — C#

Mijn zelfgeschreven oplossingen voor Advent of Code 2026.
AI dient uitsluitend als leraar: sturende vragen en kleine hints. De afspraken staan in [AGENTS.md](AGENTS.md).

## Beginnen

1. Open `AdventOfCode2026.slnx` in je C#-IDE, of open deze map in je editor met C#-ondersteuning.
2. Schrijf je eerste code in `Program.cs`. Dit bestand is bewust leeg.
3. Voer vanuit deze map `dotnet run` uit.

.NET SDK 10 is vereist en is op de huidige computer geïnstalleerd.
Zolang je nog geen ingangspunt hebt geschreven, geeft bouwen of uitvoeren fout CS5001. Dit is het verwachte gevolg van een volledig leeg startbestand.

Je bepaalt zelf hoe je je oplossingen per dag organiseert. Er zijn geen gegenereerde oplossingen, helpers of tests.
Bewaar persoonlijke puzzelinvoer in `Inputs/`; de inhoud van die map wordt niet gecommit.
Voer `dotnet run` vanuit de repositorymap uit als je relatieve bestandspaden gebruikt.

## GitHub

Stel eerst je Git-auteursnaam en e-mailadres in als dat nog niet is gebeurd.
Maak daarna de eerste commit van de klaargezette projectbestanden en publiceer de repository:

```sh
git commit -m "Set up C# workspace and hint-only tutoring rules"
gh auth login
gh repo create advent-of-code-2026 --public --source=. --remote=origin --push
```

Gebruik `--private` in plaats van `--public` als je de repository besloten wilt houden.

Daarna plaats je eigen werk met:

```sh
git add Program.cs
git commit -m "Solve day 1"
git push
```

Voeg eventuele andere zelfgeschreven bestanden expliciet toe aan de commit.
Agentinstructies sturen ondersteunde chatagents; zet automatische AI-codeaanvulling in je editor zelf uit als die actief is.
