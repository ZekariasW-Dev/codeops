namespace AddisEats.Exercises;

public static class Exercise04Receipt
{
    public static void Run()
    {
        decimal subtotal = 1480.5m;
        decimal deliveryFee = 60m;
        decimal total = subtotal + deliveryFee;

        Console.WriteLine("ADDIS EATS RECEIPT");
        Console.WriteLine($"Subtotal:  {subtotal,10:N2}");
        Console.WriteLine($"Delivery:  {deliveryFee,10:N2}");
        Console.WriteLine($"Total:     {total,10:N2}");
    }
}
