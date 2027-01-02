namespace Integer.Tasks;

public static class Integer30
{
    public static void Run()
    {
        Console.Write("Input number of the year: ");
        int year = int.Parse(Console.ReadLine()!);

        int century = year / 100;
        century = year % 100 == 0 ? century : century + 1;

        Console.WriteLine($"The Number of the Century: {century}");
    }
}