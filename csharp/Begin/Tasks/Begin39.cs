namespace Begin.Tasks;

public static class Begin39
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double c = double.Parse(Console.ReadLine()!);

        if (a == 0)
        {
            Console.WriteLine("A cannot be zero.");
            return;
        }

        double d = Math.Pow(b, 2) - 4 * a * c;
        double x1 = (-b + Math.Sqrt(d)) / (2 * a);
        double x2 = (-b - Math.Sqrt(d)) / (2 * a);

        Console.WriteLine(x1 > x2 ? $"x2 = {x2}\nx1 = {x1}" : $"x1 = {x1}\nx2 = {x2}");
    }
}