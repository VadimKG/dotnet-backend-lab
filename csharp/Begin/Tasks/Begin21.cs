namespace Begin.Tasks;

public static class Begin21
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

        Console.Write("Input x3: ");
        double x3 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y3: ");
        double y3 = double.Parse(Console.ReadLine()!);

        double a = Math.Sqrt(Math.Pow((x2 - x1), 2) + Math.Pow((y2 - y1), 2));
        double b = Math.Sqrt(Math.Pow((x3 - x2), 2) + Math.Pow((y3 - y2), 2));
        double c = Math.Sqrt(Math.Pow((x3 - x1), 2) + Math.Pow((y3 - y1), 2));
        double p = 0.5 * (a + b + c);
        Console.WriteLine($"P = {a + b + c}\nS = {Math.Sqrt(p * (p - a) * (p - b) * (p - c))}");
    }
}