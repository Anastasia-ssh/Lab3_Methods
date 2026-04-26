using System;

namespace Task2_GuardClauses
{
    class Program
    {
        //Задание 2.1

        static double? SafeDivide(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль!");
                return null;
            }

            return (double)a / b;
        }

        //2.2

        static bool RegisterUser(string name, int age, string email)
        {
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Ошибка: имя не может быть пустым!");
                return false;
            }

            if (age < 18)
            {
                Console.WriteLine($"Ошибка: пользователь {name} слишком молод ({age} лет). Нужно >= 18");
                return false;
            }

            if (!email.Contains('@'))
            {
                Console.WriteLine($"Ошибка: email '{email}' не содержит '@'!");
                return false;
            }

            Console.WriteLine($"Пользователь {name} зарегестрирован");
            Console.WriteLine($"   Возраст: {age}, Email: {email}");
            return true;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("2.1 SafeDivide()");

            Console.WriteLine($"(10, 2) = {SafeDivide(10, 2)}");  
            Console.WriteLine();

            Console.WriteLine($"(15, 3) = {SafeDivide(15, 3)}");  
            Console.WriteLine();

            Console.WriteLine($"(7, 2)  = {SafeDivide(7, 2)}");   
            Console.WriteLine();

            Console.WriteLine($"(10, 0) = {SafeDivide(10, 0)}");  
            Console.WriteLine();

            Console.WriteLine($"(0, 5)  = {SafeDivide(0, 5)}");   
            Console.WriteLine();


            // 2.2 RegisterUser()
            Console.WriteLine("2.2 Регистрация пользователя\n");

            bool result1 = RegisterUser("Иван", 25, "ivan@mail.ru");
            Console.WriteLine($"Результат: {result1}\n");

            bool result2 = RegisterUser("", 20, "test@mail.ru");
            Console.WriteLine($"Результат: {result2}\n");

            bool result3 = RegisterUser("Петр", 16, "petr@mail.ru");
            Console.WriteLine($"Результат: {result3}\n");

            bool result4 = RegisterUser("Анна", 30, "anna.ru");
            Console.WriteLine($"Результат: {result4}\n");

            bool result5 = RegisterUser(null, 25, "null@test.ru");
            Console.WriteLine($"Результат: {result5}\n");

        }
    }
}

