using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

namespace Begin;

public class Program
{
    public static void Main()
    {
        Begin40();
    }

    public static void Begin1()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"P = {4 * a}");
    }

    public static void Begin2()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S = {a * a}");
    }

    public static void Begin3()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        int b = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"S = {a * b}");
        Console.WriteLine($"P = {2 * (a + b)}");
    }

    public static void Begin4()
    {
        double p = 3.14;
        Console.Write("Input d: ");
        double d = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"L = {p * d}");
    }

    public static void Begin5()
    {
        Console.Write("Input a: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {Math.Pow(a, 3)}\nS = {6 * Math.Pow(a, 2)}");
    }

    public static void Begin6()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Input c: ");
        double c = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"V = {a * b * c}\nS = {2 * (a * b + a * c + b * c)}");
    }

    public static void Begin7()
    {
        Console.Write("input R: ");
        double R = double.Parse(Console.ReadLine()!);
        double p = 3.14;

        Console.WriteLine($"L = {2 * p * R}\nS = {p * Math.Pow(R, 2)}");
    }

    public static void Begin8()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AVG = {(a + b) / 2}");
    }

    public static void Begin9()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AVG = {Math.Sqrt(a * b)}");
    }

    public static void Begin10()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Pow(first, 2) + Math.Pow(second, 2)}\nDifference = {Math.Pow(first, 2) - Math.Pow(second, 2)}\nProduct = {Math.Pow(first, 2) * Math.Pow(second, 2)}\nQuotient = {Math.Pow(first, 2) / Math.Pow(second, 2)}");
    }

    public static void Begin11()
    {
        Console.Write("Input 1 number: ");
        double first = double.Parse(Console.ReadLine()!);

        Console.Write("Input 2 number: ");
        double second = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Sum = {Math.Abs(first) + Math.Abs(second)}\nDifference = {Math.Abs(first) - Math.Abs(second)}\nProduct = {Math.Abs(first) * Math.Abs(second)}\nQuotient = {Math.Abs(first) / Math.Abs(second)}");
    }

    public static void Begin12()
    {
        Console.Write("Input a: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input b: ");
        double b = double.Parse(Console.ReadLine()!);

        double c = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
        Console.WriteLine($"c = {c}\nP = {a + b + c}");
    }

    public static void Begin13()
    {
        Console.Write("Input R1: ");
        double R1= double.Parse(Console.ReadLine()!);

        Console.Write("Input R2: ");
        double R2 = double.Parse(Console.ReadLine()!);

        double p = 3.14;

        if(R1 < R2)
            Console.WriteLine("R1 should be greater than R2");

        else
        {
            double S1 = p * Math.Pow(R1, 2);
            double S2 = p * Math.Pow(R2, 2);
            Console.WriteLine($"S1 = {S1}\nS2 = {S2}\nS3 = {S1 - S2}");
        }
    }

    public static void Begin14()
    {
        Console.Write("L = ");
        double L = double.Parse(Console.ReadLine()!);

        double p = 3.14;
        double R = L / (2 * p);

        Console.WriteLine($"R = {R}\n S = {p * Math.Pow(R, 2)}");
    }

    public static void Begin15()
    {
        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        double p = 3.14;
        double R = Math.Sqrt(S / p);
        Console.WriteLine($"L = {2 * p * R}\n D = {2 * R}");
    }

    public static void Begin16()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Result = {Math.Abs(x2 - x1)}");
    }

    public static void Begin17()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"AC = {C - A}\nBC = {C - B}\nAC + BC = {(C - A) + (C - B)}");
    }

    public static void Begin18()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        if (!((A <= C && C <= B) || (B <= C && C <= A)))
        {
            Console.WriteLine("C should be between A and B");
            return;
        }

        double AC = Math.Abs(C - A);
        double BC = Math.Abs(C - B);
        Console.WriteLine($"The product of AC and BC: {AC * BC}");
    }

    public static void Begin19()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y1: ");
        double y1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y2: ");
        double y2 = double.Parse(Console.ReadLine()!);

        double a = Math.Abs(x2 - x1);
        double b = Math.Abs(y2 - y1);
        Console.WriteLine($"P = {2 * (a + b)}\nS = {a * b}");
    }

    public static void Begin20()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y1: ");
        double y1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y2: ");
        double y2 = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Distance = {Math.Sqrt(Math.Pow((x1 - x2), 2) + Math.Pow((y2 - y1), 2))}");
        return;
    }

    public static void Begin21()
    {
        Console.Write("Input x1: ");
        double x1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y1: ");
        double y1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x2: ");
        double x2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y2: ");
        double y2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input x3: ");
        double x3 = double.Parse(Console.ReadLine()!);

        Console.Write("Input y3: ");
        double y3 = double.Parse(Console.ReadLine()!);

        double a = Math.Sqrt(Math.Pow((x2 - x1), 2) + Math.Pow((y2 - y1), 2));
        double b = Math.Sqrt(Math.Pow((x3 - x2), 2) + Math.Pow((y3 - y2), 2));
        double c = Math.Sqrt(Math.Pow((x3 - x1), 2) + Math.Pow((y3 - y1), 2));
        double p = 0.5 * (a + b + c);
        Console.WriteLine($"P = {a + b + c}\nS = {Math.Sqrt(p * (p - a) * (p - b) * (p - c))}");
    }

    public static void Begin22()
    {
        int A = 1;
        int B = 2;
        int C;

        C = B;
        B = A;
        A = C;

        Console.WriteLine($"A = {A}\nB = {B}");
        return;
    }

    public static void Begin23()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        double E = C;

        C = B;
        B = A;
        A = E;

        Console.WriteLine($"A = {A}\nB = {B}\nC = {C}");
        return;
    }

    public static void Begin24()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double B = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double C = double.Parse(Console.ReadLine()!);

        double E = A;

        A = B;
        B = C;
        C = E;

        Console.WriteLine($"A = {A}\nB = {B}\nC = {C}");
    }

    public static void Begin25()
    {
        Console.Write("Input x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 3 * Math.Pow(x, 6) - 6 * Math.Pow(x, 2) - 7;
        Console.WriteLine($"y = {y}");
    }

    public static void Begin26()
    {
        Console.Write("Input x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 4 * Math.Pow(x - 3, 6) - 7 * Math.Pow(x - 3, 3) + 2;
        Console.WriteLine($"y = {y}");
    }

    public static void Begin27()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        A = A * A;
        Console.WriteLine($"A^2 = {A}");

        A = A * A;
        Console.WriteLine($"A^4 = {A}");

        A = A * A;
        Console.WriteLine($"A^8 = {A}");
    }

    public static void Begin28()
    {
        Console.Write("Input A: ");
        double A = double.Parse(Console.ReadLine()!);

        double A2 = A * A;
        Console.WriteLine($"A^2 = {A2}");

        A = A2 * A;
        Console.WriteLine($"A^3 = {A}");

        A = A * A2;
        Console.WriteLine($"A^5 = {A}");

        A2 = A * A;
        Console.WriteLine($"A^10 = {A}");

        A = A2 * A;
        Console.WriteLine($"A^15 = {A}");
    }

    public static void Begin29()
    {
        Console.Write("Input α: ");
        double alpha = double.Parse(Console.ReadLine()!);

        const double pi = 3.14;
        if(alpha > 0 && alpha < 360)
        {
            double rad = alpha * (pi / 180);
            Console.WriteLine($"Rad: {rad}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a value between 0 and 360.");
        }
    }

    public static void Begin30()
    {
        Console.Write("Input α: ");
        double alpha = double.Parse(Console.ReadLine()!);

        const double pi = 3.14;

        if (0 < alpha && alpha < 2 * pi)
        {
            double rad = alpha * (180 / pi);
            Console.WriteLine($"Rad: {rad}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a value between 0 and 2π.");
        }
    }

    public static void Begin31()
    {
        Console.Write("Input T: ");
        double t_f = double.Parse(Console.ReadLine()!);

        double t_c = (t_f - 32) * 5 / 9;
        Console.WriteLine($"T = {t_c}");
    }

    public static void Begin32()
    {
        Console.Write("Input T:");
        double t_c = double.Parse(Console.ReadLine()!);

        double t_f = (t_c * 9) / 5 + 32;
        Console.WriteLine($"T = {t_f}");
    }

    public static void Begin33()
    {
        Console.Write("Input kg: ");
        double x = double.Parse(Console.ReadLine()!);

        Console.Write("Input price: ");
        double price = double.Parse(Console.ReadLine()!);

        Console.Write("Input y kg: ");
        double y = double.Parse(Console.ReadLine()!);

        double one_kg = price / x;
        double y_kg = y * price  / x;
        Console.WriteLine($"For 1kg: {one_kg}\nFor {y}kg: {y_kg}");
    }

    public static void Begin34()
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

    public static void Begin35()
    {
        Console.Write("Input V: ");
        double V = double.Parse(Console.ReadLine()!);

        Console.Write("Input U: ");
        double U = double.Parse(Console.ReadLine()!);

        Console.Write("Input T1: ");
        double T1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input T2: ");
        double T2 = double.Parse(Console.ReadLine()!);

        double S1 = V * T1;
        double S2 = (V - U) * T2;

        double S = S1 + S2;
        Console.WriteLine($"S = {S}");
    }

    public static void Begin36()
    {
        Console.Write("Input V1: ");
        double V1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input V2: ");
        double V2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        Console.Write("Input T: ");
        double T = double.Parse(Console.ReadLine()!);

        double result = S + T * (V1 + V2);
        Console.WriteLine($"Result = {result}");
    }

    public static void Begin37()
    {
        Console.Write("Input V1: ");
        double v1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input V2: ");
        double v2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input S: ");
        double S = double.Parse(Console.ReadLine()!);

        Console.Write("Input T: ");
        double T = double.Parse(Console.ReadLine()!);

        double result = Math.Abs(S - T * (v1 + v2));
        Console.WriteLine($"Result: {result}");
    }

    public static void Begin38()
    {
        Console.Write("Input A: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double b = double.Parse(Console.ReadLine()!);

        if (a == 0)
        {
            Console.WriteLine("A cannot be zero.");
            return;
        }

        double x = -b / a;
        Console.WriteLine($"x: {x}");
    }

    public static void Begin39()
    {
        Console.Write("Input A: ");
        double a = double.Parse(Console.ReadLine()!);

        Console.Write("Input B: ");
        double b = double.Parse(Console.ReadLine()!);

        Console.Write("Input C: ");
        double c = double.Parse(Console.ReadLine()!);

        if (a == 0)
        {
            Console.WriteLine("A cannot be zero.");
            return;
        }

        double d = Math.Pow(b, 2) - 4 * a * c;
        double x1 = (-b + Math.Sqrt(d)) / (2 * a);
        double x2 = (-b - Math.Sqrt(d)) / (2 * a);

        Console.WriteLine(x1 > x2 ? $"x2 = {x2}\nx1 = {x1}" : $"x1 = {x1}\nx2 = {x2}");
    }

    public static void Begin40()
    {
        Console.Write("Input A1: ");
        double a1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input B1: ");
        double b1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input C1: ");
        double c1 = double.Parse(Console.ReadLine()!);

        Console.Write("Input A2: ");
        double a2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input B2: ");
        double b2 = double.Parse(Console.ReadLine()!);

        Console.Write("Input C2: ");
        double c2 = double.Parse(Console.ReadLine()!);

        double d = a1 * b2 - a2 * b1;
        double x = (c1 * b2 - c2 * b1) / d;
        double y = (a1 * c2 - a2 * c1) / d;

        Console.WriteLine($"x = {x}\ny = {y}");
    }
}