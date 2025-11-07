using System;

public class PointLocation
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Введите координату x точки A:");
        double x = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите координату y точки A:");
        double y = Convert.ToDouble(Console.ReadLine());

        // Определяем признаки точки (положительная или отрицательная координата)
        bool isXPositive = x > 0;
        bool isYPositive = y > 0;

        // Используем switch для определения четверти
        string quadrant = GetQuadrant(isXPositive, isYPositive);

        switch (quadrant)
        {
            case "Fourth":
                Console.WriteLine("Точка A лежит в четвертой четверти.");
                break;
            default:
                Console.WriteLine("Точка A не лежит в четвертой четверти.");
                break;
        }
    }

    public static string GetQuadrant(bool xPositive, bool yPositive)
    {
        // Создаем комбинацию значений x и y
        string combination = (xPositive ? "Positive" : "Negative") + "," + (yPositive ? "Positive" : "Negative");

        // Используем switch для определения четверти
        switch (combination)
        {
            case "Positive,Negative":
                return "Fourth";
            default:
                return "Other";
        }
    }
}

