namespace Begin.Tasks;

public static class Begin37
{
    public static void Run()
    {
        Console.Write("Input V1: ");
        double v1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input V2: ");
        double v2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        Console.Write("Input T: ");
        double T = double.Parse(Console.ReadLine()!);

        double result = Math.Abs(S - T * (v1 + v2));
        Console.WriteLine($"Result: {result}");
    }
}