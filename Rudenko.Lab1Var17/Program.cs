using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsyncArmstrongLab
{
    class Program
    {
        // Основний метод (точка входу)
        static async Task Main(string[] args)
        {   Console.OutputEncoding =System.Text.Encoding.UTF8;
            // Виведення інформації про виконавця
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Практична робота №1. Варіант 17");
            Console.WriteLine("Студентка: [Руденко О.В]");
            Console.WriteLine("Група: [2]");
            Console.WriteLine("Завдання: Пошук чисел Армстронга асинхронно.");
            Console.WriteLine("--------------------------------------------------\n");

            Console.WriteLine("Натисніть Enter для запуску обчислень...");
            Console.ReadLine();

            Console.WriteLine("Запускаємо асинхронний метод CalculateAsync...");
            Console.WriteLine("Основний потік залишається вільним.\n");

            int maxRange = 100000;

            // Виклик асинхронного методу з очікуванням (await)
            List<int> results = await CalculateAsync(maxRange);

            // Виведення результатів
            Console.WriteLine($"\nЗнайдено чисел Армстронга (діапазон 1-{maxRange}):");
            Console.WriteLine(string.Join(", ", results));

            Console.WriteLine("\nРоботу завершено.");
            Console.ReadKey();
        }

        /// <summary>
        /// Асинхронний метод для пошуку чисел Армстронга.
        /// Використовує Task.Run для виконання роботи в окремому потоці.
        /// </summary>
        static async Task<List<int>> CalculateAsync(int range)
        {
            return await Task.Run(() =>
            {
                List<int> foundNumbers = new List<int>();

                for (int i = 1; i <= range; i++)
                {
                    if (IsArmstrong(i))
                    {
                        foundNumbers.Add(i);
                    }
                }
                return foundNumbers;
            });
        }

        // Метод перевірки числа
        static bool IsArmstrong(int n)
        {
            int temp = n;
            int sum = 0;
            int digits = n.ToString().Length;

            while (temp > 0)
            {
                int digit = temp % 10;
                sum += (int)Math.Pow(digit, digits);
                temp /= 10;
            }
            return sum == n;
        }
    }
}
