namespace Integer.Tasks;

public static class Integer05
{
    public static void Run()
    {
        Console.Write("Input A: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        int b = int.Parse(Console.ReadLine()!);

        if (a > b && b > 0)
        {
            int count = a / b;
            int remainder = a % b;
            Console.WriteLine($"Count: {count}\nRemainder: {remainder}");
        }
        else
        {
            Console.WriteLine("Wrong input");
        }
    }
}