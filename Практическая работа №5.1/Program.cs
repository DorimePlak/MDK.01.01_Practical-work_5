using System;
namespace Практическая_работа__5._1
{
    class Program_10
    {
        static void Main()
        {
            int[] mas = new int[] { 4, 8, 5, 2, 10, 9, 7, 3 };

            Console.WriteLine("Исходный массив:");
            foreach (int num in mas)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();

            for (int i = 0; i < mas.Length - 1; i += 2)
            {
                int temp = mas[i];
                mas[i] = mas[i + 1];
                mas[i + 1] = temp;
            }

            Console.WriteLine("\nМассив после обмена:");
            foreach (int num in mas)
            {
                Console.Write($"{num} ");
            }
        }
    }
} //Задание номер 10