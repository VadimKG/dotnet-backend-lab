namespace Begin.Tasks;

public static class Begin34
{
    public static void Run()
    {
        Console.Write("Input X: ");
        double x_kg = double.Parse(Console.ReadLine()!);

        Console.Write("Input A: ");
        double a_price = double.Parse(Console.ReadLine()!);

        Console.Write("Input Y: ");
        double y_kg = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double b_price = double.Parse(Console.ReadLine()!);

        double one_kg_xa = a_price / x_kg;
        double one_kg_yb = b_price / y_kg;
        double ratio = one_kg_xa / one_kg_yb;

        Console.WriteLine($"1 kg of X costs: {one_kg_xa}\n1 kg of Y costs: {one_kg_yb}\nX is {ratio} times more expensive than Y");
    }
}