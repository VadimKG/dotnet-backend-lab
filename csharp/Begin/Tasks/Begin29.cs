namespace Begin.Tasks;

public static class Begin29
{
    public static void Run()
    {
        Console.Write("Input α: ");
        double alpha = double.Parse(Console.ReadLine()!);

        const double pi = 3.14;
        if (alpha > 0 && alpha < 360)
        {
            double rad = alpha * (pi / 180);
            Console.WriteLine($"Rad: {rad}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a value between 0 and 360.");
        }
    }
}