using System;

class PrintOdd
{
    static void Main()
    {
        Console.WriteLine("Odd numbers from 1 to 50:");
        for (int o = 1; o <= 50; o += 2)
        {
            Console.Write(o + " ");
        }
    }
}
