namespace Begin.Tasks;

public static class Begin05
{
    public static void Run()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {Math.Pow(a, 3)}\nS = {6 * Math.Pow(a, 2)}");
    }

}