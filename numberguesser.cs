using System;

class NumberGuessingGame
{
    static void Main(string[] args)
    {
        // Create a Random object to generate random numbers
        Random random = new Random();

        // Define the range for the random number
        int minNumber = 1;
        int maxNumber = 100;

        // Generate a random target number
        int targetNumber = random.Next(minNumber, maxNumber + 1); // +1 to include maxNumber

        int guess = 0;
        int attempts = 0;

        Console.WriteLine("Welcome to the Number Guessing Game! Let's see how good are ya.");
        Console.WriteLine($"So, I'm thinking of a number between {minNumber} and {maxNumber}.");
        Console.WriteLine("Try to guess it!");

        // Game loop
        while (guess != targetNumber)
        {
            Console.Write("Enter your guess here. Only numbers:");
            string input = Console.ReadLine();

            // Attempt to parse the user's input
            if (int.TryParse(input, out guess))
            {
                attempts++;

                if (guess < targetNumber)
                {
                    Console.WriteLine("Tss, too low my friend! Try a higher one.");
                }
                else if (guess > targetNumber)
                {
                    Console.WriteLine("Oopsie, too high! Try a lower one.");
                }
                else
                {
                    Console.WriteLine($"Congratulations! You guessed the number {targetNumber} in {attempts} attempts.");
                }
            }
            else
            {
                Console.WriteLine("That's not a valid number chico! Please enter a valid number.");
            }
        }

        Console.WriteLine("Thanks for playing!");
        Console.ReadKey(); // Keep the console open until a key is pressed
    }
}