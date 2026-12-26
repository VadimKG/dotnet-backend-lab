namespace Begin.Tasks;

public static class Begin18
{
    public static void Run()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        if (!((A <= C && C <= B) || (B <= C && C <= A)))
        {
            Console.WriteLine("C should be between A and B");
            return;
        }

        double AC = Math.Abs(C - A);
        double BC = Math.Abs(C - B);
        Console.WriteLine($"The product of AC and BC: {AC * BC}");
    }
}