using System;

namespace Task4_Tuples
{
    class Program
    {

        //4.1 Минимальное и максимальное
        static (int min, int max) FindMinMax(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return (0, 0);

            int min = numbers[0];
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];

                if (numbers[i] > max)
                    max = numbers[i];
            }
            return (min, max);
        }

        //4.2 Статистика по массиву

        static (double sum, double average, int count) CalculateStats(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return (0, 0, 0);

            double sum = 0;
            int count = numbers.Length;

            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }

            double average = sum / count;

            return (sum, average, count);
        }



        static void Main(string[] args)
        {
            Console.WriteLine("Задание 4\n");

            // 4.1
            Console.WriteLine("4.1");

            int[] arr = { 3, 7, 2, 9, 5 };
            var result = FindMinMax(arr);
            Console.WriteLine("[3, 7, 2, 9, 5]");
            Console.WriteLine($"Min: {result.min}, Max: {result.max}"); 
            Console.WriteLine();

            //4.2
            Console.WriteLine("4.2");

            int[] data = { 4, 7, 2, 9, 3 };
            var stats = CalculateStats(data);
            Console.WriteLine("[4, 7, 2, 9, 3]");
            Console.WriteLine($"Сумма: {stats.sum}, Среднее: {stats.average}, Количество: {stats.count}");
        }
    }
}
