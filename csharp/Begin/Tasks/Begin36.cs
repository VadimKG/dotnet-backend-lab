namespace Begin.Tasks;

public static class Begin36
{
    public static void Run()
    {
        Console.Write("Input V1: ");
        double V1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input V2: ");
        double V2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        Console.Write("Input T: ");
        double T = double.Parse(Console.ReadLine()!);

        double result = S + T * (V1 + V2);
        Console.WriteLine($"Result = {result}");
    }
}