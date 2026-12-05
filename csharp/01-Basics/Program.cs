Console.Write("Purchase amount: ");
string input = Console.ReadLine()!;

if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
{
    Console.WriteLine("Invalid input.");
    return;
}

decimal discount = 0m;

if (amount >= 500m)
{
    discount = 0.15m;
}
else if (amount >= 200m)
{
    discount = 0.10m;
}

decimal finalPrice = amount - (amount * discount);
Console.WriteLine("Final price: " + finalPrice);