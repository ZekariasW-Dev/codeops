namespace AddisEats.Exercises;

public static class Exercise07NullableStrings
{
    public static void Run()
    {
        string? customerName = null;

        int lengthWithCheck;
        if (customerName is not null)
        {
            lengthWithCheck = customerName.Length;
        }
        else
        {
            lengthWithCheck = 0;
        }

        int lengthWithCoalescing = customerName?.Length ?? 0;
        int? lengthWithConditional = customerName?.Length;

        Console.WriteLine($"Explicit null check: {lengthWithCheck}");
        Console.WriteLine($"With ??: {lengthWithCoalescing}");
        Console.WriteLine($"With ?.: {lengthWithConditional?.ToString() ?? "null"}");
    }
}
