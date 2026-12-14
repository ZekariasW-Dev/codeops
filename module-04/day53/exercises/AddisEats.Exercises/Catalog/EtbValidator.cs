namespace AddisEats.Catalog;

public static class EtbValidator
{
    public static void ValidatePositiveAmount(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentException("ETB amount must be greater than zero.", nameof(amount));
        }

        Console.WriteLine($"Valid amount: {amount:N2} ETB");
    }
}
