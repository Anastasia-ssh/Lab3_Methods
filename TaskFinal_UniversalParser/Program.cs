using System;
using System.IO;

namespace TaskFinal_UniversalParser
{
    class Program
    {
        static (string name, int age, string email, string city) ParsePerson(
            string line,
            out bool success)
        {
            success = false;

            if (string.IsNullOrEmpty(line))
                return ("", 0, "", "");

            string[] parts = line.Split(',');

            if (parts.Length != 4)
                return ("", 0, "", "");

            string name = parts[0].Trim();
            string ageStr = parts[1].Trim();
            string email = parts[2].Trim();
            string city = parts[3].Trim();

            if (string.IsNullOrEmpty(name))
                return ("", 0, "", "");

            if (!int.TryParse(ageStr, out int age))
                return ("", 0, "", "");

            if (age < 0 || age > 150)
                return ("", 0, "", "");

            if (!email.Contains('@'))
                return ("", 0, "", "");

            if (string.IsNullOrEmpty(city))
                return ("", 0, "", "");

            success = true;
            return (name, age, email, city);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Итоговое задание\n");

            string filePath = "data.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Ошибка, файл '{filePath}' не найден");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

            int successCount = 0;
            int errorCount = 0;

            Console.WriteLine("Результаты обработки:\n");

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                Console.Write($"Строка {i + 1}: '{lines[i]}' - ");

                var person = ParsePerson(lines[i], out bool success);

                if (success)
                {

                    Console.WriteLine($"   Имя: {person.name}, Возраст: {person.age}, Email: {person.email}, Город: {person.city}");
                    successCount++;
                }
                else
                {
                    Console.WriteLine("Ошибка");
                    errorCount++;
                }
            }

            Console.WriteLine("\nСтатистика");
            Console.WriteLine($"Всего строк обработано: {successCount + errorCount}");
            Console.WriteLine($"Успешно: {successCount}");
            Console.WriteLine($"С ошибками: {errorCount}");
        }
    }
}
