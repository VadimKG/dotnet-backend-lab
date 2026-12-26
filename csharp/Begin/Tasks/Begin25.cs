namespace Begin.Tasks;

public static class Begin25
{
    public static void Run()
    {
        Console.Write("Input x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 3 * Math.Pow(x, 6) - 6 * Math.Pow(x, 2) - 7;
        Console.WriteLine($"y = {y}");
    }
}