namespace Begin.Tasks;

public static class Begin31
{
    public static void Run()
    {
        Console.Write("Input T: ");
        double t_f = double.Parse(Console.ReadLine()!);

        double t_c = (t_f - 32) * 5 / 9;
        Console.WriteLine($"T = {t_c}");
    }
}