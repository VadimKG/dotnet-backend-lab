namespace Begin.Tasks;

public static class Begin33
{
    public static void Run()
    {
        Console.Write("Input kg: ");
        double x = double.Parse(Console.ReadLine()!);

        Console.Write("Input price: ");
        double price = double.Parse(Console.ReadLine()!);

        Console.Write("Input y kg: ");
        double y = double.Parse(Console.ReadLine()!);

        double one_kg = price / x;
        double y_kg = y * price / x;
        Console.WriteLine($"For 1kg: {one_kg}\nFor {y}kg: {y_kg}");
    }
}