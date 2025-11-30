using System;

namespace MathMenuApp
{
    class Program
    {
        // Глобальные переменные для хранения введённых чисел
        static double num1 = 0;
        static double num2 = 0;
        static bool numbersEntered = false;

        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterNumbers();
                        break;
                    case "2":
                        Add();
                        break;
                    case "3":
                        Subtract();
                        break;
                    case "4":
                        Divide();
                        break;
                    case "5":
                        Power();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine(); // пустая строка для читаемости
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Меню ===");
            Console.WriteLine("1. Ввести два числа");
            Console.WriteLine("2. Выполнить сложение");
            Console.WriteLine("3. Выполнить вычитание");
            Console.WriteLine("4. Выполнить деление");
            Console.WriteLine("5. Возвести число в степень");
            Console.WriteLine("0. Выйти");
            Console.Write("Выберите пункт меню: ");
        }

        static void EnterNumbers()
        {
            Console.Write("Введите первое число: ");
            while (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.Write("Некорректный ввод. Повторите ввод первого числа: ");
            }

            Console.Write("Введите второе число: ");
            while (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.Write("Некорректный ввод. Повторите ввод второго числа: ");
            }

            numbersEntered = true;
            Console.WriteLine($"Числа введены: {num1} и {num2}");
        }

        static void Add()
        {
            if (!numbersEntered)
            {
                Console.WriteLine("Сначала введите два числа (пункт 1).");
                return;
            }
            double result = num1 + num2;
            Console.WriteLine($"{num1} + {num2} = {result}");
        }

        static void Subtract()
        {
            if (!numbersEntered)
            {
                Console.WriteLine("Сначала введите два числа (пункт 1).");
                return;
            }
            double result = num1 - num2;
            Console.WriteLine($"{num1} - {num2} = {result}");
        }

        static void Divide()
        {
            if (!numbersEntered)
            {
                Console.WriteLine("Сначала введите два числа (пункт 1).");
                return;
            }
            if (num2 == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль запрещено.");
                return;
            }
            double result = num1 / num2;
            Console.WriteLine($"{num1} / {num2} = {result}");
        }

        static void Power()
        {
            if (!numbersEntered)
            {
                Console.WriteLine("Сначала введите два числа (пункт 1).");
                return;
            }
            double result = Math.Pow(num1, num2);
            Console.WriteLine($"{num1} ^ {num2} = {result}");
        }
    }
}