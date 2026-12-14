using AddisEats.Catalog;

Console.WriteLine("ADDIS EATS — DAY 53 EXERCISES");

Console.WriteLine("\nEXERCISE 1 — DELIVERY FEE");
Console.WriteLine($"Positional: {DeliveryFeeCalculator.DeliveryFee("Bole", true):N2} ETB");
Console.WriteLine($"Named argument: {DeliveryFeeCalculator.DeliveryFee(area: "Bole", isVip: false):N2} ETB");
Console.WriteLine($"Default VIP argument: {DeliveryFeeCalculator.DeliveryFee("Kazanchis"):N2} ETB");

Console.WriteLine("\nEXERCISE 2 — METHOD OVERLOADING");
DescribeOverloads.Run();

Console.WriteLine("\nEXERCISE 3 — RESTAURANT CLASS");
var restaurant = new Restaurant(1, "Addis Injera", "Bole");
Console.WriteLine(restaurant.DisplayName);
restaurant.Name = "Addis Traditional Food";
Console.WriteLine(restaurant.DisplayName);
// restaurant.Id = 2; // Does not compile: Id is init-only.

Console.WriteLine("\nEXERCISE 4 — RECORD AND CLASS EQUALITY");
var firstRecord = new CustomerRecord("Sara", "0911000000");
var secondRecord = new CustomerRecord("Sara", "0911000000");
Console.WriteLine($"Two equal records: {firstRecord == secondRecord}");

var firstClass = new CustomerClass("Sara", "0911000000");
var secondClass = new CustomerClass("Sara", "0911000000");
Console.WriteLine($"Two separate class instances equal: {firstClass == secondClass}");

Console.WriteLine("\nEXERCISE 5 — LINQ CHAINS");
Exercise05LinqQueries.Run();

Console.WriteLine("\nEXERCISE 6 — DISCOUNT INTERFACE");
var amount = 500m;
DiscountCalculator.PrintDiscount(new TenPercentDiscount(), amount);
DiscountCalculator.PrintDiscount(new FiftyBirrDiscount(), amount);
DiscountCalculator.PrintDiscount(new TwentyPercentDiscount(), amount);

Console.WriteLine("\nEXERCISE 7 — TRY / CATCH / FINALLY");
try
{
    EtbValidator.ValidatePositiveAmount(0m);
}
catch (ArgumentException exception)
{
    Console.WriteLine($"Caught exception: {exception.Message}");
}
finally
{
    Console.WriteLine("Finally block ran.");
}

Console.WriteLine("\nDAY 53 EXERCISES FINISHED.");
