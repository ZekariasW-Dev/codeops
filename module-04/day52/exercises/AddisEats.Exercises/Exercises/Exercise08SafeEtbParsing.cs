using System.Globalization;

namespace AddisEats.Exercises;

public static class Exercise08SafeEtbParsing
{
    public static void Run()
    {
        Console.Write("Enter an ETB amount: ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            Console.WriteLine("Invalid amount. Please enter a number.");
            return;
        }

        if (amount <= 0m)
        {
            Console.WriteLine("Invalid amount. The amount must be greater than zero.");
            return;
        }

        Console.WriteLine($"Amount: {amount:N2} ETB");
    }
}
