namespace Begin.Tasks;

public static class Begin12
{
    public static void Run()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        double c = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
        Console.WriteLine($"c = {c}\nP = {a + b + c}");
    }
}