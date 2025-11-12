using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== БАГАТОФУНКЦІОНАЛЬНА ПРОГРАМА ===\n");

        // 1️⃣ Калькулятор
        Console.WriteLine("1️⃣ Калькулятор:");
        Console.Write("Введіть перше число: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введіть друге число: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Введіть операцію (+, -, *, /): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine();
        double result = Calculator(a, b, op);
        Console.WriteLine($"Результат: {result}\n");

        // 2️⃣ Перевірка простого числа
        Console.WriteLine("2️⃣ Перевірка простого числа:");
        Console.Write("Введіть число: ");
        int num = int.Parse(Console.ReadLine());
        Console.WriteLine(IsPrime(num) ? "Це просте число." : "Це не просте число.");
        Console.WriteLine();

        // 3️⃣ Конвертація валют
        Console.WriteLine("3️⃣ Конвертація валют:");
        Console.Write("Введіть суму в гривнях: ");
        double uah = double.Parse(Console.ReadLine());
        Console.Write("Введіть курс долара: ");
        double rate = double.Parse(Console.ReadLine());
        double usd = ConvertCurrency(uah, rate);
        Console.WriteLine($"{uah} грн = {usd:F2} USD\n");

        // 4️⃣ Пошук найменшого і найбільшого елементів
        Console.WriteLine("4️⃣ Пошук найменшого і найбільшого елементів:");
        int[] arr = { 4, 9, -3, 7, 15, -1 };
        (int min, int max) = FindMinMax(arr);
        Console.WriteLine($"Мінімум: {min}, Максимум: {max}\n");

        // 5️⃣ Робота з рядками
        Console.WriteLine("5️⃣ Робота з рядками:");
        Console.Write("Введіть рядок: ");
        string text = Console.ReadLine();
        (int vowels, int consonants) = CountLetters(text);
        Console.WriteLine($"Голосних: {vowels}, Приголосних: {consonants}\n");

        // 6️⃣ Геометричний калькулятор
        Console.WriteLine("6️⃣ Геометричний калькулятор:");
        GeometryCalculator();
    }

    // 🔹 1. Калькулятор
    static double Calculator(double x, double y, char operation)
    {
        switch (operation)
        {
            case '+': return x + y;
            case '-': return x - y;
            case '*': return x * y;
            case '/': return y != 0 ? x / y : double.NaN;
            default:
                Console.WriteLine("Невідома операція!");
                return 0;
        }
    }

    // 🔹 2. Перевірка простого числа
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    // 🔹 3. Конвертація валют (UAH → USD)
    static double ConvertCurrency(double amountUAH, double rate)
    {
        return amountUAH / rate;
    }

    // 🔹 4. Знайти мінімальний і максимальний елементи масиву
    static (int, int) FindMinMax(int[] array)
    {
        int min = array[0], max = array[0];
        foreach (int x in array)
        {
            if (x < min) min = x;
            if (x > max) max = x;
        }
        return (min, max);
    }

    // 🔹 5. Підрахунок голосних і приголосних
    static (int, int) CountLetters(string input)
    {
        string vowelsStr = "AEIOUYАЕЄИІЇОУЮЯaeiouyаеєиіїоуюя";
        int vowels = 0, consonants = 0;
        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                if (vowelsStr.Contains(c))
                    vowels++;
                else
                    consonants++;
            }
        }
        return (vowels, consonants);
    }

    // 🔹 6. Геометричний калькулятор
    static void GeometryCalculator()
    {
        Console.WriteLine("Виберіть фігуру:");
        Console.WriteLine("1 — Коло");
        Console.WriteLine("2 — Прямокутник");
        Console.WriteLine("3 — Куб");
        Console.Write("Ваш вибір: ");
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("Введіть радіус кола: ");
                double r = double.Parse(Console.ReadLine());
                double circleArea = Math.PI * r * r;
                Console.WriteLine($"Площа кола = {circleArea:F2}");
                break;

            case 2:
                Console.Write("Введіть довжину: ");
                double length = double.Parse(Console.ReadLine());
                Console.Write("Введіть ширину: ");
                double width = double.Parse(Console.ReadLine());
                double rectangleArea = length * width;
                Console.WriteLine($"Площа прямокутника = {rectangleArea:F2}");
                break;

            case 3:
                Console.Write("Введіть довжину ребра куба: ");
                double edge = double.Parse(Console.ReadLine());
                double cubeArea = 6 * edge * edge;
                double cubeVolume = Math.Pow(edge, 3);
                Console.WriteLine($"Площа поверхні куба = {cubeArea:F2}");
                Console.WriteLine($"Об’єм куба = {cubeVolume:F2}");
                break;

            default:
                Console.WriteLine("Невідомий вибір!");
                break;
        }
    }
}
