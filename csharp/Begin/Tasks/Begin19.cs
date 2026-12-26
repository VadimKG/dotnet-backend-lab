namespace Begin.Tasks;

public static class Begin19
{
    public static void Run()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y1: ");
        double y1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y2: ");
        double y2 = double.Parse(Console.ReadLine()!);

        double a = Math.Abs(x2 - x1);
        double b = Math.Abs(y2 - y1);
        Console.WriteLine($"P = {2 * (a + b)}\nS = {a * b}");
    }
}