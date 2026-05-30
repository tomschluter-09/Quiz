// See https://aka.ms/new-console-template for more information

Random rnd = new Random();
int score = 0;
int i = 1;

while (i <= 10)
{
    int number1 = rnd.Next(1, 11);
    int number2 = rnd.Next(1, 11);
    int räkneSätt = rnd.Next(1, 5);

    int correctAnswer = 0;
    string symbol = "";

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

    Console.WriteLine("Fråga " + i + ": Vad är " + number1 + " " + symbol + " " + number2 + "?");

    int playerAnswer;

    while (true)
    {
        Console.Write("Svar: ");
        string userInput = Console.ReadLine();

        bool isNumber = int.TryParse(userInput, out playerAnswer);

        if (isNumber)
        {
            break;
        }
        else
        {
            Console.WriteLine("Skriv en siffra");
        }
    }

    if (playerAnswer == correctAnswer)
    {
        Console.WriteLine("Rätt");
        score++;
    }
    else
    {
        Console.WriteLine("Fel, rätt svar: " + correctAnswer);
    }

    Console.WriteLine();
    i++;
}

Console.WriteLine("Du fick " + score + " av 10 poäng.");
