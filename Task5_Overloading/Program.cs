using System;

namespace Task5_Overloading
{
    // 5.1: Калькулятор
    class Calculator
    {
        public int Sum(int a, int b)
        {
            return a + b;
        }

        public int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        public double Sum(double a, double b)
        {
            return a + b;
        }
        public int Sum(int[] numbers)
        {
            int total = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                total += numbers[i];
            }
            return total;
        }
    }

    // 5.2 Вывод информации

    class Logger
    {
        public void PrintInfo(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }

        public void PrintInfo(string message, int code)
        {
            Console.WriteLine($"[INFO] {message} (code: {code})");
        }

        public void PrintInfo(string message, int code, bool isError)
        {
            if (isError)
                Console.WriteLine($"[ERROR] {message} (code: {code})");
            else
                Console.WriteLine($"[INFO] {message} (code: {code})");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 5\n");

            // 5.1
            Console.WriteLine("5.1");

            Calculator calc = new();
            Console.WriteLine(calc.Sum(5, 3));                     
            Console.WriteLine(calc.Sum(5, 3, 2));                  
            Console.WriteLine(calc.Sum(2.5, 3.7));                  
            Console.WriteLine(calc.Sum(new int[] { 1, 2, 3, 4 })); 

            Console.WriteLine();

            //5.2
            Console.WriteLine("5.2");

            Logger log = new();
            log.PrintInfo("Старт");                
            log.PrintInfo("Обработка", 101);         
            log.PrintInfo("Ошибка", 500, true);      

        }
    }
}