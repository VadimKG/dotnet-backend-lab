namespace Begin.Tasks;

public static class Begin35
{
    public static void Run()
    {
        Console.Write("Input V: ");
        double V = double.Parse(Console.ReadLine()!);

        Console.Write("Input U: ");
        double U = double.Parse(Console.ReadLine()!);

        Console.Write("Input T1: ");
        double T1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input T2: ");
        double T2 = double.Parse(Console.ReadLine()!);

        double S1 = V * T1;
        double S2 = (V - U) * T2;

        double S = S1 + S2;
        Console.WriteLine($"S = {S}");
    }
}