using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter side A: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter side B: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter side C: ");
        double c = Convert.ToDouble(Console.ReadLine());

        if (a == b && b == c)
            Console.WriteLine("The triangle is Equilateral.");
        else if (a == b || b == c || a == c)
            Console.WriteLine("The triangle is Isosceles.");
        else
            Console.WriteLine("The triangle is Scalene.");
    }
}
