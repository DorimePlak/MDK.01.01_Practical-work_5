using System;
namespace Практическая_работа__5._2
{
    class Program_6
    {
        static void Main()
        {
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine() ?? "1");

            int[,] matrix = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i + j < n)
                    {
                        matrix[i, j] = i + j + 1;
                    }
                    else
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            Console.WriteLine($"\nМатрица {n}x{n}:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix[i, j],3}");
                }
                Console.WriteLine();
            }
        }
    }
} // Задание номер 6