namespace Begin.Tasks;

public static class Begin16
{
    public static void Run()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Result = {Math.Abs(x2 - x1)}");
    }
}