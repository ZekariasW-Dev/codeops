namespace AddisEats.Catalog;

public static class Exercise05LinqQueries
{
    public static void Run()
    {
        List<Order> orders =
        [
            new("Abel", "Bole", 650m, new DateTime(2026, 5, 10)),
            new("Mimi", "Kazanchis", 900m, new DateTime(2026, 5, 12)),
            new("Sara", "Bole", 480m, new DateTime(2026, 5, 11)),
            new("Dawit", "Bole", 750m, new DateTime(2026, 5, 13)),
            new("Hana", "Kazanchis", 1200m, new DateTime(2026, 5, 14)),
            new("Liya", "Piassa", 300m, new DateTime(2026, 5, 9)),
            new("Yonas", "Bole", 520m, new DateTime(2026, 5, 15))
        ];

        var boleOrdersOver500 = orders
            .Where(order => order.Area == "Bole" && order.TotalEtb > 500m)
            .ToList();

        var customerNames = orders
            .Select(order => order.CustomerName)
            .OrderBy(name => name)
            .ToList();

        decimal kazanchisRevenue = orders
            .Where(order => order.Area == "Kazanchis")
            .Sum(order => order.TotalEtb);

        var page3 = orders
            .OrderByDescending(order => order.CreatedAt)
            .Skip((3 - 1) * 10)
            .Take(10)
            .ToList();

        Console.WriteLine("Bole orders over 500 ETB:");
        boleOrdersOver500.ForEach(order => Console.WriteLine($"{order.CustomerName}: {order.TotalEtb:N2} ETB"));

        Console.WriteLine($"Customer names: {string.Join(", ", customerNames)}");
        Console.WriteLine($"Kazanchis revenue: {kazanchisRevenue:N2} ETB");
        Console.WriteLine($"Page 3 order count: {page3.Count}");
    }
}
