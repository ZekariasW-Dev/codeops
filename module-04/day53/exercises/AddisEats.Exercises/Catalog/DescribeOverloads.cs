namespace AddisEats.Catalog;

public static class DescribeOverloads
{
    public static void Describe(int value) =>
        Console.WriteLine($"The int overload was chosen: {value}");

    public static void Describe(string value) =>
        Console.WriteLine($"The string overload was chosen: {value}");

    public static void Describe(decimal value) =>
        Console.WriteLine($"The decimal overload was chosen: {value:N2}");

    public static void Run()
    {
        Describe(42);
        Describe("Injera");
        Describe(125.50m);
    }
}

/*
Attempted fourth overload:

public static int Describe(int value) => value;

Compiler error: CS0111 — a type cannot contain another member called
'Describe' with the same parameter types. C# does not allow methods
to be overloaded by return type alone.
*/
