using AddisEats.OrderBook.Models;

namespace AddisEats.OrderBook.Services;

public class OrderBook
{
    private readonly List<Order> _orders = [];

    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _orders.Add(order);
    }

    public IEnumerable<Order> GetOrdersForArea(string area) =>
        _orders
            .Where(order => order.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(order => order.Total);

    public decimal GetTotalRevenue() =>
        _orders.Sum(order => order.Total);

    public string? GetBusiestCategory() =>
        _orders
            .SelectMany(order => order.Lines)
            .GroupBy(line => line.Item.Category)
            .Select(group => new { Category = group.Key, Quantity = group.Sum(line => line.Quantity) })
            .OrderByDescending(group => group.Quantity)
            .Select(group => group.Category)
            .FirstOrDefault();

    public IEnumerable<Order> GetPage(int pageNumber)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be at least 1.", nameof(pageNumber));

        return _orders
            .OrderBy(order => order.CreatedAt)
            .Skip((pageNumber - 1) * 5)
            .Take(5);
    }
}
