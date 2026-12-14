namespace AddisEats.Exercises;

public static class Exercise03PrimitiveTypes
{
    public static void Run()
    {
        sbyte tableNumber = 12;
        byte tableCapacity = 6;
        short dailyOrderCount = 320;
        ushort menuItemCount = 450;
        int restaurantId = 14;
        uint customerCount = 1200;
        long totalOrdersSinceLaunch = 250000;
        ulong totalViews = 1500000;
        float foodRating = 4.7f;
        double deliveryDistanceKm = 3.8;
        decimal mealPriceEtb = 450.50m;
        char currencySymbol = 'B';
        bool isRestaurantOpen = true;

        Console.WriteLine($"sbyte: {tableNumber}");
        Console.WriteLine($"byte: {tableCapacity}");
        Console.WriteLine($"short: {dailyOrderCount}");
        Console.WriteLine($"ushort: {menuItemCount}");
        Console.WriteLine($"int: {restaurantId}");
        Console.WriteLine($"uint: {customerCount}");
        Console.WriteLine($"long: {totalOrdersSinceLaunch}");
        Console.WriteLine($"ulong: {totalViews}");
        Console.WriteLine($"float: {foodRating}");
        Console.WriteLine($"double: {deliveryDistanceKm}");
        Console.WriteLine($"decimal: {mealPriceEtb}");
        Console.WriteLine($"char: {currencySymbol}");
        Console.WriteLine($"bool: {isRestaurantOpen}");
    }
}
