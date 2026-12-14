namespace AddisEats.Exercises;

public static class Exercise05IntegerDivision
{
    public static void Run()
    {
        int integerResult = 7 / 2;
        decimal decimalResult = (decimal)7 / 2;

        Console.WriteLine($"7 / 2 as int: {integerResult}");
        Console.WriteLine($"7 / 2 as decimal: {decimalResult}");

        // I would use decimal to split a delivery fee three ways because money can include fractional values.
    }
}
