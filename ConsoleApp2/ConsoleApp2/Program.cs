using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static List<int> numbers = new List<int>();
    static event Action GenerationCompleted;

    static void Main()
    {
        // Потоки-аналізатори
        Thread t1 = new Thread(FindMax);
        Thread t2 = new Thread(FindMin);
        Thread t3 = new Thread(FindAverage);

        // Підписка на подію
        GenerationCompleted += () => t1.Start();
        GenerationCompleted += () => t2.Start();
        GenerationCompleted += () => t3.Start();

        // Потік генерації
        Thread generator = new Thread(GenerateNumbers);
        generator.Start();

        generator.Join(); // чекаємо завершення генерації

        // Чекаємо завершення всіх потоків
        t1.Join();
        t2.Join();
        t3.Join();

        Console.WriteLine("\nГотово!");
        Console.ReadLine();
    }

    static void GenerateNumbers()
    {
        Random rand = new Random();

        for (int i = 0; i < 1000; i++)
        {
            numbers.Add(rand.Next(0, 5001));
        }

        Console.WriteLine("Генерація завершена!");

        // Виклик події
        GenerationCompleted?.Invoke();
    }

    static void FindMax()
    {
        int max = int.MinValue;

        foreach (var n in numbers)
        {
            if (n > max) max = n;
        }

        Console.WriteLine($"Максимум: {max}");
    }

    static void FindMin()
    {
        int min = int.MaxValue;

        foreach (var n in numbers)
        {
            if (n < min) min = n;
        }

        Console.WriteLine($"Мінімум: {min}");
    }

    static void FindAverage()
    {
        double sum = 0;

        foreach (var n in numbers)
        {
            sum += n;
        }

        double avg = sum / numbers.Count;

        Console.WriteLine($"Середнє: {avg:F2}");
    }
}