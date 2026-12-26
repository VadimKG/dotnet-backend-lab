namespace Begin.Tasks;

public static class Begin38
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double b = double.Parse(Console.ReadLine()!);

        if (a == 0)
        {
            Console.WriteLine("A cannot be zero.");
            return;
        }

        double x = -b / a;
        Console.WriteLine($"x: {x}");
    }
}