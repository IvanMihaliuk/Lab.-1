using System;

class Program
{
    static void Main()
    {
        // Alege ce problemă vrei să rulezi
        Problema1();
        //Problema2();
        //Problema3();
    }

    // 1. Ecuația de gradul 1
    static void Problema1()
    {
        Console.Write("a=");
        double a = double.Parse(Console.ReadLine());

        Console.Write("b=");
        double b = double.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
                Console.WriteLine("Infinit de solutii");
            else
                Console.WriteLine("Nu exista solutie");
        }
        else
        {
            Console.WriteLine("x=" + (-b / a));
        }
    }

    // 2. Ecuația de gradul 2
    static void Problema2()
    {
        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());
        double c = double.Parse(Console.ReadLine());

        double d = b * b - 4 * a * c;

        if (a == 0)
        {
            Console.WriteLine(-c / b);
            return;
        }

        if (d < 0)
            Console.WriteLine("Nu are solutii reale");
        else if (d == 0)
            Console.WriteLine(-b / (2 * a));
        else
        {
            Console.WriteLine((-b + Math.Sqrt(d)) / (2 * a));
            Console.WriteLine((-b - Math.Sqrt(d)) / (2 * a));
        }
    }

    // 3. Divizibilitate
    static void Problema3()
    {
        int n = int.Parse(Console.ReadLine());
        int k = int.Parse(Console.ReadLine());

        if (n % k == 0)
            Console.WriteLine("Se divide");
        else
            Console.WriteLine("Nu se divide");
    }
}
