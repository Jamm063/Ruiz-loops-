using System;

class SumOfSquares
{
    static void Main()
    {
        int sum = 0;
        for (int s = 1; s <= 10; s++)
        {
            sum += s * s;
        }

        Console.WriteLine($"The sum of squares of first 10 numbers = {sum}");
    }
}
