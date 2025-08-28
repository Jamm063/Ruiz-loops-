using System;

class SumOddDigits
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int num = Convert.ToInt32(Console.ReadLine());
        int sum = 0, remain = num;

        do
        {
            int digit = remain % 10;
            if (digit % 2 != 0)
            {
                sum += digit;
            }
            remain /= 10;
        } while (remain > 0);

        Console.WriteLine("Sum of odd digits = " + sum);
    }
}
