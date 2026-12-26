namespace Begin.Tasks;

public static class Begin11
{
    public static void Run()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Abs(first) + Math.Abs(second)}\n" +
            $"Difference = {Math.Abs(first) - Math.Abs(second)}\n" +
            $"Product = {Math.Abs(first) * Math.Abs(second)}\n" +
            $"Quotient = {Math.Abs(first) / Math.Abs(second)}");
    }
}