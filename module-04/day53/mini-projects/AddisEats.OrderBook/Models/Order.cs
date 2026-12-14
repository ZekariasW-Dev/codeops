namespace AddisEats.OrderBook.Models;

public class Order
{
    public string Customer { get; }
    public string Area { get; }
    public DateTime CreatedAt { get; }
    public List<OrderLine> Lines { get; }
    public decimal Total => Lines.Sum(line => line.LineTotal);

    public Order(string customer, string area, IEnumerable<OrderLine> lines, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(customer))
            throw new ArgumentException("Customer name is required.", nameof(customer));

        if (string.IsNullOrWhiteSpace(area))
            throw new ArgumentException("Delivery area is required.", nameof(area));

        Customer = customer;
        Area = area;
        CreatedAt = createdAt;
        Lines = lines?.ToList() ?? throw new ArgumentNullException(nameof(lines));

        if (Lines.Count == 0)
            throw new ArgumentException("An order must contain at least one line.", nameof(lines));
    }
}
