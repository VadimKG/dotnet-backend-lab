namespace Integer.Tasks;

public static class Integer25
{
    public static void Run()
    {
        Console.Write("Input K: ");
        int k = int.Parse(Console.ReadLine()!);

        int day = (k + 3) % 7;

        //Console.WriteLine($"Number of the day: {day}");

        switch (day)
        {
            case 1:
                Console.WriteLine("Day 1 - Monday");
                break;
            case 2:
                Console.WriteLine("Day 2 - Tuesday");
                break;
            case 3:
                Console.WriteLine("Day 3 - Wednesday");
                break;
            case 4:
                Console.WriteLine("Day 4 - Thursday");
                break;
            case 5:
                Console.WriteLine("Day 5 - Friday");
                break;
            case 6:
                Console.WriteLine("Day 6 - Saturday");
                break;
            case 0:
                Console.WriteLine("Day 0 - Sunday");
                break;
        }
    }
}