using System;
using System.Collections.Generic;
using System.Linq;

// Задание 4: Класс для работы с коллекцией
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

// Задание 3: Класс уведомлений
class NotificationService
{
    public event Action<string> MessageReceived;

    public void SendMessage(string message)
    {
        MessageReceived?.Invoke(message);
    }
}

// Основной класс программы
class Program
{
    // Задание 1: Делегат для математических операций
    delegate int MathOperation(int a, int b);

    static void Main()
    {
        Console.WriteLine("=== Задание 1: Базовые лямбда-выражения ===");

        // Выраженческие лямбды (одна строка)
        MathOperation add = (x, y) => x + y;
        MathOperation subtract = (x, y) => x - y;

        // Блочная лямбда (с фигурными скобками и return)
        MathOperation multiply = (x, y) =>
        {
            Console.WriteLine($"Умножаем {x} и {y}");
            return x * y;
        };

        Console.WriteLine($"5 + 3 = {add(5, 3)}");
        Console.WriteLine($"5 - 3 = {subtract(5, 3)}");
        Console.WriteLine($"5 * 3 = {multiply(5, 3)}");


        Console.WriteLine("\n=== Задание 2: Встроенные делегаты ===");

        // Func — возвращает значение
        Func<int, int, int> divide = (a, b) => a / b;
        Console.WriteLine($"10 / 2 = {divide(10, 2)}");

        // Action — не возвращает значение
        Action<string> print = msg => Console.WriteLine($"[Action] {msg}");
        print("Привет из лямбды!");

        // Predicate — возвращает bool
        Predicate<int> isEven = n => n % 2 == 0;
        Console.WriteLine($"8 чётное? {isEven(8)}");

        // Захват переменной извне (closure)
        int threshold = 10;
        Predicate<int> isGreaterThanThreshold = n => n > threshold;
        Console.WriteLine($"15 > {threshold}? {isGreaterThanThreshold(15)}");


        Console.WriteLine("\n=== Задание 3: Лямбды в событиях ===");

        var notifier = new NotificationService();

        // Подписка через лямбду
        Action<string> handler1 = msg => Console.WriteLine($"[Уведомление 1] {msg}");
        Action<string> handler2 = msg => Console.WriteLine($"[Уведомление 2] {msg}");

        notifier.MessageReceived += handler1;
        notifier.MessageReceived += handler2;

        notifier.SendMessage("Новое сообщение!");

        // Отписка
        notifier.MessageReceived -= handler1;
        notifier.SendMessage("После отписки");


        Console.WriteLine("\n=== Задание 4: Лямбды в LINQ ===");

        var people = new List<Person>
        {
            new Person { Name = "Анна", Age = 25 },
            new Person { Name = "Борис", Age = 17 },
            new Person { Name = "Вера", Age = 30 }
        };

        // Where — фильтрация
        var adults = people.Where(p => p.Age >= 18).ToList();

        // Select — проекция
        var names = people.Select(p => p.Name).ToList();

        // OrderBy — сортировка
        var sorted = people.OrderBy(p => p.Age).ToList();

        Console.WriteLine("Совершеннолетние:");
        adults.ForEach(p => Console.WriteLine($"- {p.Name}, {p.Age}"));

        Console.WriteLine("Имена: " + string.Join(", ", names));

        Console.WriteLine("По возрасту:");
        sorted.ForEach(p => Console.WriteLine($"- {p.Name} ({p.Age})"));


        Console.WriteLine("\n=== Задание 5: Захват переменных ===");

        // Правильный захват в цикле
        var actions = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            int localCopy = i; // важно: копия!
            actions.Add(() => Console.WriteLine($"Захвачено: {localCopy}"));
        }

        foreach (var act in actions)
            act(); // Выведет: 0, 1, 2

        // Замыкание: лямбда "помнит" внешнее окружение
        int counter = 0;
        Func<int> increment = () =>
        {
            counter++;
            return counter;
        };

        Console.WriteLine($"Счётчик: {increment()}"); // 1
        Console.WriteLine($"Счётчик: {increment()}"); // 2


        Console.WriteLine("\nГотово!");
    }
}