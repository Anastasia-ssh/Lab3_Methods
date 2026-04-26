using System;

namespace Task6_OptionalParams
{
    class Program
    {

        //6.1

        static void CreateOrder(string productName, int quantity = 1, double discount = 0, bool needDelivery = false)
        {
            Console.WriteLine($"Заказ: {productName}");
            Console.WriteLine($"Количество: {quantity}");
            Console.WriteLine($"Скидка: {discount}%");
            Console.WriteLine($"Доставка: {(needDelivery ? "Да" : "Нет")}");
            Console.WriteLine($"Итого: {100 * quantity * (1 - discount / 100)} руб.");
            Console.WriteLine();
        }


        //6.2

        static void FindUsers(string name = "", int minAge = 0, string city = "", string department = "")
        {
            Console.WriteLine($"Поиск: имя='{name}', возраст>={minAge}, город='{city}', отдел='{department}'");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Задание 6\n");

            // 6.1
            Console.WriteLine("6.1\n");


            Console.WriteLine("1. Только название:");
            CreateOrder("Ноутбук");

            Console.WriteLine("2. Название и количество:");
            CreateOrder("Мышь", 3);

            Console.WriteLine("3. Название, количество и скидка:");
            CreateOrder("Клавиатура", 2, 15);

            Console.WriteLine("4. Все параметры (именованные, другой порядок):");
            CreateOrder("Монитор", needDelivery: true, discount: 10, quantity: 1);

            //6.2 
            Console.WriteLine("6.2\n");

            Console.WriteLine("1. Все из Москвы:");
            FindUsers(city: "Москва");

            Console.WriteLine("2. Все старше 25:");
            FindUsers(minAge: 25);

            Console.WriteLine("3. Ивановы из IT:");
            FindUsers(name: "Иван", department: "IT");

            Console.WriteLine("4. Отдел Продажи, возраст от 18:");
            FindUsers(department: "Продажи", minAge: 18);

           
        }
    }
}