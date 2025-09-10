using System;

namespace Lab1_Task10
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            string b = "text";
            double c = 5.5;

            Console.WriteLine("Переменная 1: {0}, переменная 2: {1}, переменная 3: {2}", a, b, c);
            Console.WriteLine("Переменная 1: {0}, переменная 3: {2}, переменная 2: {1}", a, b, c);
            Console.WriteLine("Переменная 2: {1}, переменная 1: {0}, переменная 3: {2}", a, b, c);
            Console.WriteLine("Переменная 2: {1}, переменная 3: {2}, переменная 1: {0}", a, b, c);
            Console.WriteLine("Переменная 3: {2}, переменная 1: {0}, переменная 2: {1}", a, b, c);
            Console.WriteLine("Переменная 3: {2}, переменная 2: {1}, переменная 1: {0}", a, b, c);
        }
    }
}