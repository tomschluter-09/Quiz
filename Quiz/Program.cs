// See https://aka.ms/new-console-template for more information

// Initialisera slumpgenerator, poäng och räknare för frågor
Random rnd = new Random();
int score = 0;
int i = 1;

// Loopa genom 10 mattefrågor
while (i <= 10)
{
    // Generera två slumpmässiga tal mellan 1-10 och en räkneoperation (1-4)
    int number1 = rnd.Next(1, 11);
    int number2 = rnd.Next(1, 11);
    int räkneSätt = rnd.Next(1, 5);

    // Variabel för korrekt svar och operator-symbol
    int correctAnswer = 0;
    string symbol = "";

    // Välj räkneoperation baserat på slumptalet
    if (räkneSätt == 1)
    {
        correctAnswer = number1 + number2;
        symbol = "+";
    }
    else if (räkneSätt == 2)
    {
        correctAnswer = number1 - number2;
        symbol = "-";
    }
    else if (räkneSätt == 3)
    {
        correctAnswer = number1 * number2;
        symbol = "*";
    }
    else if (räkneSätt == 4)
    {
        correctAnswer = number1 / number2;
        symbol = "/";
    }

    // Visa frågan till användaren
    Console.WriteLine("Fråga " + i + ": Vad är " + number1 + " " + symbol + " " + number2 + "?");

    int playerAnswer;

    // Loopa tills användaren matar in ett giltigt heltal
    while (true)
    {
        Console.Write("Svar: ");
        string userInput = Console.ReadLine();

        // Försök att konvertera användarens inmatning till ett heltal
        bool isNumber = int.TryParse(userInput, out playerAnswer);

        if (isNumber)
        {
            break;
        }
        else
        {
            // Uppmana användaren att mata in en siffra
            Console.WriteLine("Skriv en siffra");
        }
    }

    // Kontrollera om svaret är korrekt och uppdatera poängen
    if (playerAnswer == correctAnswer)
    {
        Console.WriteLine("Rätt");
        score++;
    }
    else
    {
        Console.WriteLine("Fel, rätt svar: " + correctAnswer);
    }

    // Lägg till tom rad för bättre läsbarhet
    Console.WriteLine();
    i++;
}

// Visa slutresultat
Console.WriteLine("Du fick " + score + " av 10 poäng.");
