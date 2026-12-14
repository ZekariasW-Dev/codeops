using System.Globalization;

const int numberOfTopUps = 5;
const decimal maximumTopUpEtb = 5000m;
List<TopUp> topUps = new();

Console.WriteLine("==============================================");
Console.WriteLine("       ADDIS EATS — TELEBIRR TOP-UP");
Console.WriteLine("==============================================");

for (int i = 1; i <= numberOfTopUps; i++)
{
    Console.WriteLine($"\nCUSTOMER {i}");
    string customerName = ReadCustomerName();
    string network = ReadNetwork();
    decimal amount = ReadAmount(maximumTopUpEtb);

    decimal bonusRate = network switch
    {
        "Ethio Telecom" => 0.05m,
        "Safaricom" => 0.03m,
        _ => 0m
    };

    decimal bonus = amount * bonusRate;
    if (amount >= 1000m)
    {
        bonus += 20m;
    }

    decimal finalAmount = amount + bonus;
    topUps.Add(new TopUp(customerName, network, amount, bonus, finalAmount));
}

Console.WriteLine("\n================ TOP-UP SUMMARY ================");
Console.WriteLine($"{"Customer",-18} {"Network",-16} {"Top-up",12} {"Bonus",12} {"Total",12}");
Console.WriteLine(new string('-', 72));

decimal grandTotal = 0m;
foreach (TopUp topUp in topUps)
{
    Console.WriteLine($"{topUp.CustomerName,-18} {topUp.Network,-16} {topUp.Amount,12:N2} {topUp.Bonus,12:N2} {topUp.FinalAmount,12:N2}");
    grandTotal += topUp.FinalAmount;
}

Console.WriteLine(new string('-', 72));
Console.WriteLine($"{"GRAND TOTAL",-46} {grandTotal,14:N2} ETB");
Console.WriteLine("================================================");

static string ReadCustomerName()
{
    while (true)
    {
        Console.Write("Customer name: ");
        string? name = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(name))
            return name.Trim();

        Console.WriteLine("Name cannot be empty. Please try again.");
    }
}

static string ReadNetwork()
{
    while (true)
    {
        Console.Write("Network (Ethio Telecom / Safaricom): ");
        string? value = Console.ReadLine();

        if (string.Equals(value?.Trim(), "Ethio Telecom", StringComparison.OrdinalIgnoreCase))
            return "Ethio Telecom";

        if (string.Equals(value?.Trim(), "Safaricom", StringComparison.OrdinalIgnoreCase))
            return "Safaricom";

        Console.WriteLine("Enter Ethio Telecom or Safaricom.");
    }
}

static decimal ReadAmount(decimal maximumAmount)
{
    while (true)
    {
        Console.Write("Top-up amount (ETB): ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            Console.WriteLine("Invalid amount. Enter a number, for example 500 or 1250.50.");
            continue;
        }

        if (amount <= 0m || amount > maximumAmount)
        {
            Console.WriteLine($"Amount must be greater than 0 and no more than {maximumAmount:N2} ETB.");
            continue;
        }

        return amount;
    }
}

public record TopUp(string CustomerName, string Network, decimal Amount, decimal Bonus, decimal FinalAmount);
