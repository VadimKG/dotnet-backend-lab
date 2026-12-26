using Integer.Tasks;

namespace Integer;

public static class Program
{
    public static void Main()
    {
        Console.Write("Task number: ");
        int task = int.Parse(Console.ReadLine()!);

        switch (task)
        {
            case 1: Integer01.Run(); break;
            case 2: Integer02.Run(); break;
            case 3: Integer03.Run(); break;
            case 4: Integer04.Run(); break;
            case 5: Integer05.Run(); break;
            default: Console.WriteLine("Unknown task."); break;
        }
    }
}