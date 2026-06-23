using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Калькулятор деления ===\n");
        
        // Примеры использования
        Console.WriteLine("Примеры использования:");
        Console.WriteLine($"  10 / 5 = {Divide(10, 5)}");
        Console.WriteLine($"  15 / 4 = {Divide(15, 4):F2}");
        Console.WriteLine($"  -20 / 4 = {Divide(-20, 4)}");
        Console.WriteLine($"  -15 / -3 = {Divide(-15, -3)}");
        Console.WriteLine($"  7 / 2 = {Divide(7, 2):F1}");
        
        // Запуск всех тестов
        RunAllTests();
        
        Console.WriteLine("\n✅ Программа успешно завершена!");
    }
    
    /// <summary>
    /// Деление двух целых чисел (возвращает double)
    /// </summary>
    static double Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно!");
        
        return (double)a / b;
    }
    
    /// <summary>
    /// Деление двух дробных чисел
    /// </summary>
    static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно!");
        
        return a / b;
    }
    
    /// <summary>
    /// Деление с целочисленным результатом (остаток отбрасывается)
    /// </summary>
    static int DivideInt(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно!");
        
        return a / b;
    }
    
    /// <summary>
    /// Деление с остатком (возвращает частное и остаток)
    /// </summary>
    static (int quotient, int remainder) DivideWithRemainder(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно!");
        
        int quotient = a / b;
        int remainder = a % b;
        return (quotient, remainder);
    }
    
    /// <summary>
    /// Запускает все тесты
    /// </summary>
    static void RunAllTests()
    {
        Console.WriteLine("\n=== Запуск тестов ===\n");
        
        int passedTests = 0;
        int totalTests = 8;
        
        try
        {
            // Тест 1: Деление целых чисел
            double result1 = Divide(10, 5);
            System.Diagnostics.Debug.Assert(Math.Abs(result1 - 2.0) < 0.0001, 
                "Тест 1: 10 / 5 должно быть 2");
            Console.WriteLine($"✅ Тест 1 пройден: 10 / 5 = {result1}");
            passedTests++;
            
            // Тест 2: Деление с дробным результатом
            double result2 = Divide(7, 2);
            System.Diagnostics.Debug.Assert(Math.Abs(result2 - 3.5) < 0.0001, 
                "Тест 2: 7 / 2 должно быть 3.5");
            Console.WriteLine($"✅ Тест 2 пройден: 7 / 2 = {result2:F1}");
            passedTests++;
            
            // Тест 3: Деление отрицательных чисел
            double result3 = Divide(-20, 4);
            System.Diagnostics.Debug.Assert(Math.Abs(result3 - (-5.0)) < 0.0001, 
                "Тест 3: -20 / 4 должно быть -5");
            Console.WriteLine($"✅ Тест 3 пройден: -20 / 4 = {result3}");
            passedTests++;
            
            // Тест 4: Деление двух отрицательных чисел
            double result4 = Divide(-15, -3);
            System.Diagnostics.Debug.Assert(Math.Abs(result4 - 5.0) < 0.0001, 
                "Тест 4: -15 / -3 должно быть 5");
            Console.WriteLine($"✅ Тест 4 пройден: -15 / -3 = {result4}");
            passedTests++;
            
            // Тест 5: Деление дробных чисел
            double result5 = Divide(7.5, 2.5);
            System.Diagnostics.Debug.Assert(Math.Abs(result5 - 3.0) < 0.0001, 
                "Тест 5: 7.5 / 2.5 должно быть 3");
            Console.WriteLine($"✅ Тест 5 пройден: 7.5 / 2.5 = {result5:F1}");
            passedTests++;
            
            // Тест 6: Деление с остатком
            var result6 = DivideWithRemainder(17, 5);
            System.Diagnostics.Debug.Assert(result6.quotient == 3 && result6.remainder == 2, 
                "Тест 6: 17 / 5 = 3 (остаток 2)");
            Console.WriteLine($"✅ Тест 6 пройден: 17 / 5 = {result6.quotient} (остаток {result6.remainder})");
            passedTests++;
            
            // Тест 7: Деление на 1
            double result7 = Divide(42, 1);
            System.Diagnostics.Debug.Assert(Math.Abs(result7 - 42.0) < 0.0001, 
                "Тест 7: 42 / 1 должно быть 42");
            Console.WriteLine($"✅ Тест 7 пройден: 42 / 1 = {result7}");
            passedTests++;
            
            // Тест 8: Деление числа на себя
            double result8 = Divide(25, 25);
            System.Diagnostics.Debug.Assert(Math.Abs(result8 - 1.0) < 0.0001, 
                "Тест 8: 25 / 25 должно быть 1");
            Console.WriteLine($"✅ Тест 8 пройден: 25 / 25 = {result8}");
            passedTests++;
            
            Console.WriteLine($"\n✅ Все {passedTests} из {totalTests} тестов успешно пройдены!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Ошибка в тестах: {ex.Message}");
        }
    }
}