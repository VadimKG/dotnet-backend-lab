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
            case 6: Integer06.Run(); break;
            case 7: Integer07.Run(); break;
            case 8: Integer08.Run(); break;
            case 9: Integer09.Run(); break;
            case 10: Integer10.Run(); break;
            case 11: Integer11.Run(); break;
            case 12: Integer12.Run(); break;
            case 13: Integer13.Run(); break;
            case 14: Integer14.Run(); break;
            case 15: Integer15.Run(); break;
            case 16: Integer16.Run(); break;
            case 17: Integer17.Run(); break;
            //case 18: Integer18.Run(); break;
            default: Console.WriteLine("Unknown task."); break;
        }
    }
}