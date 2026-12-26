namespace Begin.Tasks;

public static class Begin15
{
    public static void Run()
    {
        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        double p = 3.14;
        double R = Math.Sqrt(S / p);
        Console.WriteLine($"L = {2 * p * R}\n D = {2 * R}");
    }
}