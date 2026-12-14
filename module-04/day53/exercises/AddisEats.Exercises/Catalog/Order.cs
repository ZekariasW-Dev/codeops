namespace AddisEats.Catalog;

public record Order(string CustomerName, string Area, decimal TotalEtb, DateTime CreatedAt);
