using System;

namespace Task8_ProgramKeys
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "Неизвестно";
            int age = 0;
            string city = "Неизвестно";

          
            for (int i = 0; i < args.Length; i++)
            {
               
                if (args[i] == "--name" && i + 1 < args.Length)
                {
                    name = args[i + 1];
                    i++;
                }
                else if (args[i] == "--age" && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int parsedAge))
                    {
                        age = parsedAge;
                    }
                    i++;
                }
                else if (args[i] == "--city" && i + 1 < args.Length)
                {
                    city = args[i + 1];
                    i++;
                }
            }

            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Возраст: {age}");
            Console.WriteLine($"Город: {city}");
        }
    }
}
