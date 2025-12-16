using System;

class DigitChecker
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; 

        Console.Write("Введите целое число: ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Некорректный ввод числа.");
            return;
        }

        Console.Write("Введите цифру для поиска: ");
        string digitInput = Console.ReadLine();

        if (digitInput.Length != 1 || !char.IsDigit(digitInput[0]))
        {
            Console.WriteLine("Некорректный ввод цифры.");
            return;
        }

        char digitToFind = digitInput[0];
        string numberString = number.ToString();



        bool containsDigit = numberString.Contains(digitToFind);

        if (containsDigit)
        {
            Console.WriteLine($"цифра '{digitToFind}' входит в запись числа {number}.");
        }
        else
        {
            Console.WriteLine($"цифра '{digitToFind}' не входит в запись числа {number}.");
        }
    }
}