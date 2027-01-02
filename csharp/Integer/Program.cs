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
            case 18: Integer18.Run(); break;
            case 19: Integer19.Run(); break;
            case 20: Integer20.Run(); break;
            case 21: Integer21.Run(); break;
            case 22: Integer22.Run(); break;
            case 23: Integer23.Run(); break;
            case 24: Integer24.Run(); break;
            case 25: Integer25.Run(); break;
            case 26: Integer26.Run(); break;
            case 27: Integer27.Run(); break;
            case 28: Integer28.Run(); break;
            case 29: Integer29.Run(); break;
            //case 30: Integer30.Run(); break;
            default: Console.WriteLine("Unknown task."); break;
        }
    }
}