namespace AddisEats.Exercises;

public static class Exercise06ValueAndReference
{
    public static void Run()
    {
        // int is a value type: assigning it copies the value, so changing the copy does not change the original.
        int originalOrderCount = 10;
        int copiedOrderCount = originalOrderCount;
        copiedOrderCount = 20;

        Console.WriteLine($"Original int: {originalOrderCount}");
        Console.WriteLine($"Copied int: {copiedOrderCount}");

        // List<string> is a reference type: both variables refer to the same list after assignment.
        List<string> originalMenu = new() { "Injera" };
        List<string> copiedMenu = originalMenu;
        copiedMenu.Add("Doro Wat");

        Console.WriteLine($"Original list: {string.Join(", ", originalMenu)}");
        Console.WriteLine($"Copied list: {string.Join(", ", copiedMenu)}");
    }
}
