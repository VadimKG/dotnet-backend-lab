namespace Begin.Tasks;

public static class Begin10
{
    public static void Run()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Pow(first, 2) + Math.Pow(second, 2)}\n" +
            $"Difference = {Math.Pow(first, 2) - Math.Pow(second, 2)}\n" +
            $"Product = {Math.Pow(first, 2) * Math.Pow(second, 2)}\nQ" +
            $"Quotient = {Math.Pow(first, 2) / Math.Pow(second, 2)}");
    }
}