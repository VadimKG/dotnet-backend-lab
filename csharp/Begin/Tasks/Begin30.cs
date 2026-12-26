namespace Begin.Tasks;

public static class Begin30
{
    public static void Run()
    {
        Console.Write("Input α: ");
        double alpha = double.Parse(Console.ReadLine()!);

        const double pi = 3.14;

        if (0 < alpha && alpha < 2 * pi)
        {
            double rad = alpha * (180 / pi);
            Console.WriteLine($"Rad: {rad}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a value between 0 and 2π.");
        }
    }
}