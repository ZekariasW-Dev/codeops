using AddisEats.OrderBook.Models;
using AddisEats.OrderBook.Services;

var injera = new MenuItem(1, "Injera with Shiro", "Traditional", 250m);
var doroWat = new MenuItem(2, "Doro Wat", "Traditional", 480m);
var burger = new MenuItem(3, "Beef Burger", "Fast Food", 550m);
var juice = new MenuItem(4, "Avocado Juice", "Drinks", 120m);

var orderBook = new OrderBook();

var firstOrder = new Order("Abel", "Bole",
[
    new OrderLine(injera, 2),
    new OrderLine(juice, 1)
], DateTime.Now);

Console.WriteLine("FIRST ORDER");
Console.WriteLine($"{firstOrder.Customer} - {firstOrder.Area}: {firstOrder.Total:N2} ETB");

orderBook.Add(firstOrder);
orderBook.Add(new Order("Sara", "Kazanchis",
[
    new OrderLine(doroWat, 1),
    new OrderLine(juice, 2)
], DateTime.Now.AddMinutes(-20)));

orderBook.Add(new Order("Mimi", "Bole",
[
    new OrderLine(burger, 2)
], DateTime.Now.AddMinutes(-10)));

orderBook.Add(new Order("Dawit", "Piassa",
[
    new OrderLine(injera, 1),
    new OrderLine(doroWat, 1)
], DateTime.Now.AddMinutes(-30)));

orderBook.Add(new Order("Hana", "Bole",
[
    new OrderLine(doroWat, 2)
], DateTime.Now.AddMinutes(-5)));

Console.WriteLine("\nBOLE ORDERS — TOTAL DESCENDING");
orderBook.GetOrdersForArea("Bole").ToList()
    .ForEach(order => Console.WriteLine($"{order.Customer}: {order.Total:N2} ETB"));

Console.WriteLine($"\nTOTAL REVENUE: {orderBook.GetTotalRevenue():N2} ETB");
Console.WriteLine($"BUSIEST CATEGORY: {orderBook.GetBusiestCategory() ?? "No orders yet"}");

Console.WriteLine("\nPAGE 1 (5 PER PAGE)");
orderBook.GetPage(1).ToList()
    .ForEach(order => Console.WriteLine($"{order.Customer}: {order.Total:N2} ETB"));

Console.WriteLine("\nPAGE 2 (5 PER PAGE)");
orderBook.GetPage(2).ToList()
    .ForEach(order => Console.WriteLine($"{order.Customer}: {order.Total:N2} ETB"));
