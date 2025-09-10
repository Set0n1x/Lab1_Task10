using System;

namespace Lab1_Task8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число типа double: ");
            double num = double.Parse(Console.ReadLine());

            num *= 2;
            Console.WriteLine(num);

            num -= 3;
            Console.WriteLine(num);

            num /= 5;
            Console.WriteLine(num);

            num += 7;
            Console.WriteLine(num);
        }
    }
}