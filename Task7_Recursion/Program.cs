using System;
using System.IO;  

namespace Task7_Recursion
{
    class Program
    {
        //7.1

        static int Factorial(int n)
        {
       
            if (n <= 1)
                return 1;

   
            return n * Factorial(n - 1);
        }


        // 7.2
     
        static int Fibonacci(int n)
        {
        
            if (n <= 0)
                return 0;
            if (n == 1)
                return 1;

        
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }


        //7.3

        static int SumOfDigits(int n)
        {
            
            if (n < 10)
                return n;    
            return (n % 10) + SumOfDigits(n / 10);
        }


        //7.4

        static int CountFiles(string path)
        {
            int count = 0;

            try
            {
         
                count += Directory.GetFiles(path).Length;

                foreach (string dir in Directory.GetDirectories(path))
                {
                    count += CountFiles(dir);  
                }
            }
            catch
            {
               
            }

            return count;
        }
   
        //7.5
        static void Hanoi(int n, char from, char to, char aux)
        {
            if (n == 1)
            {
                Console.WriteLine($"Переместить диск 1 с {from} на {to}");
                return;
            }

            Hanoi(n - 1, from, aux, to);

            Console.WriteLine($"Переместить диск {n} с {from} на {to}");

            Hanoi(n - 1, aux, to, from);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("7.\n");

            //7.1 
            Console.WriteLine("7.1");
            Console.WriteLine($"Factorial(5) = {Factorial(5)}");  
            Console.WriteLine($"Factorial(3) = {Factorial(3)}");   
            Console.WriteLine($"Factorial(0) = {Factorial(0)}");  
            Console.WriteLine();

            //7.2
            Console.WriteLine("7.2");
            Console.WriteLine($"Fibonacci(0)  = {Fibonacci(0)}");   
            Console.WriteLine($"Fibonacci(1)  = {Fibonacci(1)}");  
            Console.WriteLine($"Fibonacci(7)  = {Fibonacci(7)}");   
            Console.WriteLine($"Fibonacci(10) = {Fibonacci(10)}"); 
            Console.WriteLine();

            //7.3
            Console.WriteLine("7.3");
            Console.WriteLine($"SumOfDigits(123)  = {SumOfDigits(123)}");   
            Console.WriteLine($"SumOfDigits(4567) = {SumOfDigits(4567)}"); 
            Console.WriteLine($"SumOfDigits(9)    = {SumOfDigits(9)}");     
            Console.WriteLine();

            //7.4 
            Console.WriteLine("7.4 Обход папок");
            string folderPath = @"C:\Users\oreo\OneDrive\Рабочий стол\ЗАДАНИЯ\Разраб лаба 3\Lab3_Methods\papka";
            int fileCount = CountFiles(folderPath);
            Console.WriteLine($"Файлов в '{folderPath}': {fileCount}");
            Console.WriteLine();

            //7.5
            Console.WriteLine("7.5");
            Hanoi(3, 'A', 'C', 'B');

        }
    }
}