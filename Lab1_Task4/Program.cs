using System;

namespace Lab1_Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число для sbyte: ");
            sbyte sb = sbyte.Parse(Console.ReadLine());
            Console.WriteLine(sb);

            Console.Write("Введите число для ushort: ");
            ushort us = ushort.Parse(Console.ReadLine());
            Console.WriteLine(us);

            Console.Write("Введите число для int: ");
            int i = int.Parse(Console.ReadLine());
            Console.WriteLine(i);

            Console.Write("Введите число для ulong: ");
            ulong ul = ulong.Parse(Console.ReadLine());
            Console.WriteLine(ul);

            Console.Write("Введите число для decimal: ");
            decimal d = decimal.Parse(Console.ReadLine());
            Console.WriteLine(d);
        }
    }
}