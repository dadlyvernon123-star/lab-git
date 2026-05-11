using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. Ввод размера массива с клавиатуры
        Console.Write("Введите размер массива: ");
        int size;
        while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
        {
            Console.Write("Ошибка! Введите положительное целое число: ");
        }

        int[] array = new int[size];

        // 2. Заполнение массива случайными числами
        Random rnd = new Random();
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = rnd.Next(-100, 101); // числа от -100 до 100
        }

        Console.WriteLine("\nИсходный массив:");
        Console.WriteLine(string.Join(" ", array));

        // 3. Вычисление суммы элементов
        int sum = array.Sum();
        Console.WriteLine($"\nСумма элементов массива: {sum}");

        // 4. Сортировка массива с помощью LINQ
        var sortedArray = array.OrderBy(x => x).ToArray();

        Console.WriteLine("\nОтсортированный массив (по возрастанию):");
        Console.WriteLine(string.Join(" ", sortedArray));

        // Для наглядности — сортировка по убыванию
        var sortedDesc = array.OrderByDescending(x => x).ToArray();
        Console.WriteLine("\nОтсортированный массив (по убыванию):");
        Console.WriteLine(string.Join(" ", sortedDesc));

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
