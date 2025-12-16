using System;

class ReverseDigits
{
    static int ReverseNumber(int n)
    {
        int reversed = 0;
        while (n != 0)
        {
            int digit = n % 10;
            reversed = (reversed * 10) + digit;
            n /= 10;
        }
        return reversed;
    }
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; 

        Console.Write("Введите целое число:");
        if (!int.TryParse(Console.ReadLine(), out int inputNumber))
        {
            Console.WriteLine("Некорректный ввод ");
            return;
        }
        int result = ReverseNumber(inputNumber);
        Console.WriteLine($"Число в обратном порядке: {result}");
    }
}