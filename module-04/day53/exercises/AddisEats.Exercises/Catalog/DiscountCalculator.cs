namespace AddisEats.Catalog;

public static class DiscountCalculator
{
    public static void PrintDiscount(IDiscountPolicy policy, decimal amount)
    {
        Console.WriteLine($"{policy.GetType().Name}: {policy.Apply(amount):N2} ETB");
    }
}
