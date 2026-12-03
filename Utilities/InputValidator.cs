using System;

namespace ECommerceWarehouseSystem.Utilities
{
    public static class InputValidator
    {
        // Reads and validates a required text input.
        public static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException(
                        "Input stream has been closed.");
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                DisplayError("Input cannot be empty.");
            }
        }

        // Reads and validates a unique identifier.
        public static string ReadIdentifier(string prompt)
        {
            return ReadRequiredString(prompt)
                .ToUpperInvariant();
        }

        // Reads and validates a positive integer.
        public static int ReadPositiveInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException(
                        "Input stream has been closed.");
                }

                if (int.TryParse(input, out int value)
                    && value > 0)
                {
                    return value;
                }

                DisplayError(
                    "Please enter a positive whole number.");
            }
        }

        // Reads an integer within a specified range.
        public static int ReadIntegerInRange(
            string prompt, int minimum, int maximum)
        {
            if (minimum > maximum)
            {
                throw new ArgumentException(
                    "Invalid numerical range.");
            }

            while (true)
            {
                Console.Write(prompt);

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException(
                        "Input stream has been closed.");
                }

                if (int.TryParse(input, out int value)
                    && value >= minimum
                    && value <= maximum)
                {
                    return value;
                }

                DisplayError(
                    $"Enter a number from {minimum} to {maximum}.");
            }
        }

        // Requests user confirmation.
        public static bool ReadConfirmation(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + " (Y/N): ");

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new OperationCanceledException(
                        "Input stream has been closed.");
                }

                input = input.Trim().ToUpperInvariant();

                if (input == "Y" || input == "YES")
                {
                    return true;
                }

                if (input == "N" || input == "NO")
                {
                    return false;
                }

                DisplayError("Please enter Y or N.");
            }
        }

        // Displays an error notification.
        public static void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("\n[ERROR] " + message);

            Console.ResetColor();
        }

        // Displays a successful operation notification.
        public static void DisplaySuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n[SUCCESS] " + message);

            Console.ResetColor();
        }

        // Displays an informational notification.
        public static void DisplayInformation(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\n[INFORMATION] " + message);

            Console.ResetColor();
        }

        // Displays a warning notification.
        public static void DisplayWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\n[WARNING] " + message);

            Console.ResetColor();
        }

        // Pauses the console until the user presses a key.
        public static void Pause()
        {
            Console.WriteLine(
                "\nPress any key to continue...");

            Console.ReadKey(true);
        }
    }
}