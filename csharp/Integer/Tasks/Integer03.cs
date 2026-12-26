namespace Integer.Tasks;

public static class Integer03
{
    public static void Run()
    {
        Console.Write("Input Bytes: ");
        int bytes = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Kilobytes: {bytes / 1024}");
    }
}