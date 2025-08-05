using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        double ticketPrice = (age <= 12 || age >= 65) ? 7.00 : 10.00;

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
    }
}
