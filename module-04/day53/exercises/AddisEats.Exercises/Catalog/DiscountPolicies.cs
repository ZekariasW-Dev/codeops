namespace AddisEats.Catalog;

public sealed class TenPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public sealed class FiftyBirrDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}

// A third policy can be added without changing DiscountCalculator.
public sealed class TwentyPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}
