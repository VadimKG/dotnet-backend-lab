namespace Begin.Tasks;

public static class Begin07
{
    public static void Run()
    {
        Console.Write("input R: ");
        double R = double.Parse(Console.ReadLine()!);
        double p = 3.14;

        Console.WriteLine($"L = {2 * p * R}\nS = {p * Math.Pow(R, 2)}");
    }
}