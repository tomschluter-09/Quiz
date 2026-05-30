# Quiz - Matematikquiz

Ett enkelt matematikquiz skapat i C# som testar användarens kunskaper i grundläggande räkneoperationer.

## Beskrivning

Detta program presenterar 10 slumpmässigt genererade matematikfrågor. Användaren måste svara på varje fråga med rätt svar för att få poäng. Programmet stödjer följande räkneoperationer:
- Addition (+)
- Subtraktion (-)
- Multiplikation (*)
- Division (/)

## Krav

- .NET 8 eller senare
- C# 12.0 eller senare

## Hur man kör programmet

1. Klona eller hämta projektet
2. Navigera till projektmappen
3. Kör följande kommando:
   ```bash
   dotnet run
   ```

## Hur det fungerar

1. Programmet genererar två slumpmässiga tal mellan 1-10
2. En slumpmässig räkneoperation väljs
3. Användaren visas en fråga och uppmanas att mata in sitt svar
4. Programmet validerar att inmatningen är ett giltigt heltal
5. Svaret jämförs med det korrekta svaret
6. Resultatet visas och poängen uppdateras
7. Efter 10 frågor visas slutresultatet

## Exempel på körning

```
Fråga 1: Vad är 7 + 3?
Svar: 10
Rätt

Fråga 2: Vad är 8 - 5?
Svar: 2
Fel, rätt svar: 3

...

Du fick 8 av 10 poäng.
```

## Funktioner

- ? Slumpmässig generering av frågor
- ? Validering av användarinmatning
- ? Poängräkning
- ? Feedback på svar (rätt/fel)
- ? Visar rätt svar vid felaktigt svar

## Framtida förbättringar

- Möjlighet att välja svårighetsgrad
- Olika tidsfrister för varje fråga
- Möjlighet att spela igen utan att starta om programmet
- Poänghistorik

## Licens

Detta projekt är öppet för alla att använda och modifiera.
