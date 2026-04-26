using System;

namespace Task3_RefOut
{
    class Program
    {

        // 3.1 Обмен значений (ref)

        static void Swap(ref int a, ref int b)
        {
         
            int temp = a;  
            a = b;        
            b = temp;    
        }


        // 3.2 TryParse (out)

        static bool MyTryParse(string input, out int result)
        {
            result = 0;

            if (string.IsNullOrEmpty(input))
                return false;

            foreach (char c in input)
            {
                if (!char.IsDigit(c))
                    return false;
            }

          
            result = int.Parse(input);
            return true;
        }

        // Задание 3.3: Разбор строки с числами
        static bool ParseNumbers(string input, out int min, out int max)
        {
            min = 0;
            max = 0;

            if (string.IsNullOrEmpty(input))
                return false;

            string[] parts = input.Split(' ');

            if (parts.Length < 2)
                return false;

            if (!int.TryParse(parts[0], out int firstNumber))
                return false;

            min = firstNumber;
            max = firstNumber;

            for (int i = 1; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out int currentNumber))
                    return false;

                if (currentNumber < min)
                    min = currentNumber;

                if (currentNumber > max)
                    max = currentNumber;
            }

            return true;
        }

        // Главный метод
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 3.\n");

            //3.1 
            Console.WriteLine("3.1");
            int x = 5, y = 10;
            Console.WriteLine($"До: x = {x}, y = {y}");
            Swap(ref x, ref y);
            Console.WriteLine($"После: x = {x}, y = {y}");
            Console.WriteLine();

            //3.2
            Console.WriteLine("3.2");

   
            if (MyTryParse("123", out int num1))
                Console.WriteLine(num1);  
            else
                Console.WriteLine("Ошибка");

            if (MyTryParse("abc", out int num2))
                Console.WriteLine(num2);
            else
                Console.WriteLine("Ошибка");

            Console.WriteLine();

            //3.3 
            Console.WriteLine("3.3");
            if (ParseNumbers("5 12 3 8", out int minVal, out int maxVal))
                Console.WriteLine($"Min: {minVal}, Max: {maxVal}"); 
            else
                Console.WriteLine("Ошибка формата");
        }
    }
}