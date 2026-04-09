namespace InventoryManagementSystem.Helpers
{
    public static class ConsoleHelper
    {
        private const int TableWidth = 80;

        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('═', TableWidth));
            Console.WriteLine($"  {title.ToUpper()}");
            Console.WriteLine(new string('═', TableWidth));
            Console.ResetColor();
        }

        public static void PrintSeparator()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', TableWidth));
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✔  {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✘  ERROR: {message}");
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠  {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  ℹ  {message}");
            Console.ResetColor();
        }

        public static void PrintMenuOption(string key, string label)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"  [{key}]");
            Console.ResetColor();
            Console.WriteLine($" {label}");
        }

        public static string ReadInput(string prompt, bool required = true)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"  {prompt}: ");
                Console.ResetColor();
                string? input = Console.ReadLine()?.Trim();

                if (!required || !string.IsNullOrWhiteSpace(input))
                    return input ?? string.Empty;

                PrintError("This field is required. Please try again.");
            }
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string input = ReadInput(prompt);
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                PrintError($"Please enter a valid integer between {min} and {max}.");
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min = 0)
        {
            while (true)
            {
                string input = ReadInput(prompt);
                if (decimal.TryParse(input, out decimal value) && value >= min)
                    return value;

                PrintError($"Please enter a valid decimal number (minimum: {min}).");
            }
        }

        public static bool Confirm(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"  {prompt} (y/n): ");
            Console.ResetColor();
            string? input = Console.ReadLine()?.Trim().ToLower();
            return input == "y" || input == "yes";
        }

        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
            Console.WriteLine();
        }
    }
}
