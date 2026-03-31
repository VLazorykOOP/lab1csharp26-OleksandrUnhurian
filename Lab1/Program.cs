using System;

public class Program
{
    public static double ReadDouble(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) &&
                double.TryParse(input, out double value))
            {
                return value;
            }

            Console.WriteLine("Помилка! Введіть число.");
        }
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) &&
                int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Помилка! Введіть ціле число.");
        }
    }

    public static (double, double) ReadTwoDoubles(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 2 &&
                    double.TryParse(parts[0], out double x) &&
                    double.TryParse(parts[1], out double y))
                {
                    return (x, y);
                }
            }

            Console.WriteLine("Помилка! Введіть 2 числа через пробіл.");
        }
    }

    public static (int, int) ReadTwoInts(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int a) &&
                    int.TryParse(parts[1], out int b))
                {
                    return (a, b);
                }
            }

            Console.WriteLine("Помилка! Введіть 2 цілих числа.");
        }
    }

    public static double SquareAreaByPerimeter(double a)
    {
        double side = a / 4.0;
        return side * side;
    }

    public static double MaxOfTwo(double x, double y)
    {
        return (x > y) ? x : y;
    }

    public static string CheckPoint(double x, double y, double R)
    {
        double dist = x * x + y * y;

        bool insideCircle = dist < R * R;
        bool onCircle = Math.Abs(dist - R * R) < 1e-9;

        bool onX = Math.Abs(y) < 1e-9;
        bool onLine = Math.Abs(y - x) < 1e-9;

        if ((onCircle && y >= 0 && y <= x) ||
            (onX && dist <= R * R && x >= 0) ||
            (onLine && dist <= R * R && y >= 0))
        {
            return "На межі";
        }

        if (insideCircle && y > 0 && y < x)
        {
            return "Так";
        }

        return "Ні";
    }

    public static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }

    public static int DaysInMonth(int month, int year)
    {
        switch (month)
        {
            case 1: case 3: case 5: case 7:
            case 8: case 10: case 12:
                return 31;

            case 4: case 6: case 9: case 11:
                return 30;

            case 2:
                return IsLeapYear(year) ? 29 : 28;

            default:
                return -1;
        }
    }

    public static int DaysLeft(int day, int month, int year)
    {
        int total = DaysInMonth(month, year);

        if (total == -1 || day < 1 || day > total)
        {
            Console.WriteLine("Невірна дата!");
            return -1;
        }

        return total - day;
    }

    public static double CubeOfDivision(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Помилка: ділення на 0");
            return 0;
        }

        double result = (double)a / b;
        return result * result * result;
    }

    public static void Main()
    {
        double a = ReadDouble("Введіть периметр квадрата: ");
        Console.WriteLine("Площа: " + SquareAreaByPerimeter(a));

        var (x, y) = ReadTwoDoubles("\nВведіть два числа: ");
        Console.WriteLine("Максимум: " + MaxOfTwo(x, y));

        var (px, py) = ReadTwoDoubles("\nВведіть координати точки (x y): ");
        double R = ReadDouble("Введіть радіус: ");
        Console.WriteLine(CheckPoint(px, py, R));

        int day = ReadInt("\nВведіть день: ");
        int month = ReadInt("Введіть місяць: ");
        int year = ReadInt("Введіть рік: ");

        int left = DaysLeft(day, month, year);
        if (left != -1)
            Console.WriteLine("Залишилось днів: " + left);

        var (m, n) = ReadTwoInts("\nВведіть два цілих числа: ");
        Console.WriteLine("Куб частки: " + CubeOfDivision(m, n));
    }
}