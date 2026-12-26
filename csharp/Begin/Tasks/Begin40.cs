namespace Begin.Tasks;

public static class Begin40
{
    public static void Run()
    {
        Console.Write("Input A1: ");
        double a1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input B1: ");
        double b1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input C1: ");
        double c1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input A2: ");
        double a2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input B2: ");
        double b2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input C2: ");
        double c2 = double.Parse(Console.ReadLine()!);

        double d = a1 * b2 - a2 * b1;
        double x = (c1 * b2 - c2 * b1) / d;
        double y = (a1 * c2 - a2 * c1) / d;

        Console.WriteLine($"x = {x}\ny = {y}");
    }
}