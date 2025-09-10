using System;

namespace Lab1_Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = null;
            if (int.TryParse(str, out int result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Преобразование не удалось, но программа завершена успешно.");
            }
        }
    }
}