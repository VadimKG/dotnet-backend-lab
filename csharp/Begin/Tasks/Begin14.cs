namespace Begin.Tasks;

public static class Begin14
{
    public static void Run()
    {
        Console.Write("L = ");
        double L = double.Parse(Console.ReadLine()!);

        double p = 3.14;
        double R = L / (2 * p);

        Console.WriteLine($"R = {R}\n S = {p * Math.Pow(R, 2)}");
    }
}