
namespace Mastermind
{
    internal class Program
    {
        internal static void Main()
        {
            //Welcome message and instructions
            Console.WriteLine("====================================");
            Console.WriteLine("Welcome to Mastermind!");
            Console.WriteLine();

            Console.WriteLine("The computer will generate a secret code consisting of 4 numbers between 1 and 6.");
            Console.WriteLine("Your task is to guess the code in as few attempts as possible.");
            Console.WriteLine();

            Console.WriteLine("You have 10 attempts to guess the code correctly.");
            Console.WriteLine("Invalid inputs still count as attempts, so be careful!");
            Console.WriteLine();

            Console.WriteLine("After each guess, you'll receive feedback:");
            Console.WriteLine("- A '+' indicates a correct number in the correct position.");
            Console.WriteLine("- A '-' indicates a correct number in the wrong position.");
            Console.WriteLine("- No feedback means no correct numbers.");
            Console.WriteLine();

            Console.WriteLine("Press any key to start...");
            Console.WriteLine("====================================");
            Console.ReadKey();

            // Start the game loop
            bool gameResult = RunGame();

            // Display final result
            if (gameResult)
            {
                Console.WriteLine("Congratulations! You've guessed the secret code!");
            }
            else
            {
                Console.WriteLine("Better luck next time!");
            }

        }

        internal static bool RunGame()
        {
            string secretCode = GenerateSecretCode();

            //Main Game Loop for 10 attempts
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine();
                Console.Write("Enter your guess (4 numbers between 1 and 6): ");

                //Reads user input and validates it. If valid, evaluates the guess against the secret code and provides feedback.
                string userGuess = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();
                bool validInput = ValidateInput(userGuess);

                if (validInput)
                {
                    Console.WriteLine("Evaluating your guess...");
                    Console.WriteLine();

                    if (userGuess == secretCode)
                    {
                        return true; // User wins
                    }

                    string feedback = EvaluateGuess(userGuess, secretCode);

                    if (feedback.Length == 0)
                    {
                        Console.WriteLine("No matches.");
                    }
                    else
                    {
                        Console.WriteLine($"Feedback: {feedback}");
                    }
                }

                if (!validInput)
                {
                    Console.WriteLine("Please try again. Make sure to enter exactly 4 numbers between 1 and 6.");
                }

                // Notifies the user of the remaining attempts after each guess, regardless of validity.
                Console.WriteLine();
                Console.WriteLine($"Attempt {i}/10");
            }

            //Reaching this point means the user has used all 10 attempts without guessing the code correctly. The game ends and the secret code is revealed.
            Console.WriteLine("Game Over! You've used all your attempts.");
            Console.WriteLine($"The secret code was: {secretCode}");

            return false;
        }

        //Helper Functions for the Main Game Loop  
        internal static string GenerateSecretCode()
        {
            Random random = new();
            int[] code = new int[4];
            for (int i = 0; i < code.Length; i++)
            {
                code[i] = random.Next(1, 7); // Generate numbers between 1 and 6
            }
            return string.Join("", code);
        }

        internal static bool ValidateInput(string input)
        {
            if (input.Length != 4)
            {
                Console.WriteLine("Invalid input. Please enter exactly 4 numbers.");
                return false;
            }

            foreach (char c in input)
            {
                if (!char.IsDigit(c) || c < '1' || c > '6')
                {
                    Console.WriteLine("Invalid input. Please enter numbers between 1 and 6.");
                    return false;
                }
            }

            return true;
        }

        internal static string EvaluateGuess(string guess, string secretCode)
        {
            List<string> feedback = [];
            var secretRemaining = new List<char>();
            var guessRemaining = new List<char>();

            // First pass: find exact matches (+)
            for (int i = 0; i < 4; i++)
            {
                if (secretCode[i] == guess[i])
                    feedback.Add("+");
                else
                {
                    secretRemaining.Add(secretCode[i]);
                    guessRemaining.Add(guess[i]);
                }
            }

            // Second pass: find partial matches (-) from leftovers
            foreach (char c in guessRemaining)
            {
                if (secretRemaining.Contains(c))
                {
                    feedback.Add("-");
                    secretRemaining.Remove(c); // consume it so duplicates aren't double counted
                }
            }


            return string.Join("", feedback);
        }
    }
}