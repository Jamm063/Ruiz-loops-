using System;

class PowerOfNumber
{
    static void Main()
    {
        Console.Write("Enter number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter exponent: ");
        int exp = Convert.ToInt32(Console.ReadLine());

        int result = 1, count = 0;
        while (count < exp)
        {
            result *= num;
            count++;
        }

        Console.WriteLine($"{num}^{exp} = {result}");
    }
}
