using System;

namespace Lab1_Task7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите три целых числа:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());

            int part1 = 3 * a * b * c + 5 * a * b - 17 * a * c + 25 * b * c;
            int part2 = 6 * a - 9 * b + 2 * c;
            int result = 2 * part1 * part2;

            Console.WriteLine(result);
        }
    }
}