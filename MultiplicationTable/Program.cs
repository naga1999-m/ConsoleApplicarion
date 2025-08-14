using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("I'm thinking of a number between 1 and 20...");

        Random random = new Random();
        int secret = random.Next(1, 21); // 1..20
        int tries = 0;
        int maxTries = 5;
        
        while (tries < maxTries)

        while (true)
        {
            Console.Write("Enter your guess: ");
            string? input = Console.ReadLine();

            // basic input validation
            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Please enter a valid whole number.");
                continue;
            }

            if (guess < 1 || guess > 20)
            {
                Console.WriteLine("Stay within 1 to 20.");
                continue;
            }

            tries++;

            if (guess < secret)
            {
                Console.WriteLine("Too low! Try again.");
            }
            else if (guess > secret)
            {
                Console.WriteLine("Too high! Try again.");
            }
            else
            {
                Console.WriteLine($"🎉 Congratulations! You guessed it in {tries} tries.");
                return;
            }
            Console.WriteLine($"'Attempts left:");
        }
        Console.WriteLine("goodbye");
    }
}