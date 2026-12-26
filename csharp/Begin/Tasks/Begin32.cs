namespace Begin.Tasks;

public static class Begin32
{
    public static void Run()
    {
        Console.Write("Input T:");
        double t_c = double.Parse(Console.ReadLine()!);

        double t_f = (t_c * 9) / 5 + 32;
        Console.WriteLine($"T = {t_f}");
    }
}