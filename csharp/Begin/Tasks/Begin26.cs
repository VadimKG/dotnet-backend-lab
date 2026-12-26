namespace Begin.Tasks;

public static class Begin26
{
    public static void Run()
    {
        Console.Write("Input x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 4 * Math.Pow(x - 3, 6) - 7 * Math.Pow(x - 3, 3) + 2;
        Console.WriteLine($"y = {y}");
    }
}