using System;

namespace Task1_BasicMethods
{
    class Program
    {
        //1.1 Минимальное из двух чисел

        static int  GetMin(int a, int b)
        {
            if (a < b)
                return a;
            else
                return b;
        }


        //1.2 Приветствие (процедура)

        static void SayHello(string name)
        {
            Console.WriteLine($"Привет, {name}!");
        }

        //1.3 Возведение в степень

        static double Power(double baseNumber, int exponent)
        {
            double result = 1;

            if (exponent > 0)
            {
                for (int i = 0; i < exponent; i++)
                {
                    result = result * baseNumber;
                }
            }

            else if (exponent < 0)
            {
                for (int i = 0; i < -exponent; i++)
                {
                    result = result * baseNumber;
                }
                result = 1 / result;  
            }

            return result;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1. Базовые методы");

            //1.1
            Console.WriteLine("1.1 Минимальное из двух чисел GetMin(a, b)\n");
            Console.WriteLine($"(10, 5) = {GetMin(10, 5)}"); 
            Console.WriteLine($"(3, 7)  = {GetMin(3, 7)}");   
            Console.WriteLine($"(-2, -5) = {GetMin(-2, -5)}"); 
            Console.WriteLine($"(4, 4)  = {GetMin(4, 4)}");   
            Console.WriteLine();

            // 1.2
            Console.WriteLine("1.2 Приветствие");
            SayHello("Анна");   
            SayHello("Петр");   
            SayHello("Мария");  
            Console.WriteLine();

            // 1.3
            Console.WriteLine("1.3 Возведение в степень Power(a, b)");
            Console.WriteLine($"(2, 3)  = {Power(2, 3)}");  
            Console.WriteLine($"(5, 2)  = {Power(5, 2)}");   
            Console.WriteLine($"(3, 4)  = {Power(3, 4)}");  
            Console.WriteLine($"(10, 0) = {Power(10, 0)}"); 
            Console.WriteLine($"(2, -2) = {Power(2, -2)}"); 
            Console.WriteLine();
        }
    }
}
