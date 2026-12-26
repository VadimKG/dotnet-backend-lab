namespace Integer.Tasks;

public static class Integer01
{
    public static void Run()
    {
        Console.Write("Input L: ");
        int l = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Result: {l / 100}");
    }
}