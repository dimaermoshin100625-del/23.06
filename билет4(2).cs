using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 2, 8, 1, 9 };
        
        Console.WriteLine("=== Сортировка по убыванию ===\n");
        Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));
        
        // Сортируем по убыванию
        int[] sorted = SortDescending(numbers);
        
        Console.WriteLine("Отсортированный массив: " + string.Join(", ", sorted));
    }
    
    /// <summary>
    /// Сортирует массив по убыванию (возвращает новый массив)
    /// </summary>
    static int[] SortDescending(int[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));
        
        // Копируем массив
        int[] result = new int[array.Length];
        Array.Copy(array, result, array.Length);
        
        // Сортируем по возрастанию
        Array.Sort(result);
        
        // Разворачиваем для получения убывания
        Array.Reverse(result);
        
        return result;
    }
}