namespace Begin.Tasks;

public static class Begin20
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

        Console.WriteLine($"Distance = {Math.Sqrt(Math.Pow((x1 - x2), 2) + Math.Pow((y2 - y1), 2))}");
        return;
    }
}