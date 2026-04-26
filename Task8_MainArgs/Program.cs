using System;

namespace Task8_MainArgs
{
    class Program
    {

        //8.1
        static int Main(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Ошибка: нужно 3 аргумента (число, операция, число)");
                return -1;
            }

            if (!int.TryParse(args[0], out int num1))
            {
                Console.WriteLine($"Ошибка:'{args[0]}' не является числом");
                return -1;
            }

            if (!int.TryParse(args[2], out int num2))
            {
                Console.WriteLine($"Ошибка:'{args[2]}' не является числом");
                return -1;
            }

            string operation = args[1];
            int result = 0;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":

                    if (num2 == 0)
                    {
                        Console.WriteLine("Ошибка. деление на ноль");
                        return -2;
                    }
                    result = num1 / num2;
                    break;
                default:
                    Console.WriteLine($"Ошибка. неизвестная операция '{operation}'");
                    Console.WriteLine("Операции: +, -, *, /");
                    return -1;
            }

            Console.WriteLine($"{num1} {operation} {num2} = {result}");
            return 0;
        }
    }
}
