using System;

class FibonacciChecker
{
    static bool IsFibonacci(int n)
    {
        if (n < 1) return false;
        if (n == 1) return true;
        int a = 1;
        int b = 1;
        int sum = 0;



        while (sum < n)
        {
            sum = a + b;
            a = b;
            b = sum;
        }

        return sum == n;
    }
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;



        Console.Write("Введите целое число: ");
        if (!int.TryParse(Console.ReadLine(), out int inputNumber))
        {
            Console.WriteLine("Некорректный ввод числа.");
            return;
        }

        if (IsFibonacci(inputNumber))
        {
            Console.WriteLine($"число {inputNumber} является числом фибоначчи.");
        }
        else
        {
            Console.WriteLine($" число {inputNumber} не является числом фибоначчи.");
        }
    }
}