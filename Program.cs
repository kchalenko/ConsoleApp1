using System;

// структура для хранения комплексных чисел
public struct ComplexNumber
{
   
    public double Real { get; set; }

    public double Imaginary { get; set; }

    // конструктор для инициализации комплексного числа
    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    // метод для сложения двух компл ч
    public static ComplexNumber Add(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }

    // метод для вычитания двух компл ч
    public static ComplexNumber Subtract(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
    }

    // метод для умножения двух компл ч
    public static ComplexNumber Multiply(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real
        );
    }

    // метод для деления двух компл ч  
    public static ComplexNumber Divide(ComplexNumber a, ComplexNumber b)
    {
        double denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
        if (denominator == 0)
            throw new DivideByZeroException("деление на ноль невозможно");

        return new ComplexNumber(
            (a.Real * b.Real + a.Imaginary * b.Imaginary) / denominator,
            (a.Imaginary * b.Real - a.Real * b.Imaginary) / denominator
        );
    }

    // метод для вычисления модуля комплексного числа
    public double Magnitude()
    {
        return Math.Sqrt(Real * Real + Imaginary * Imaginary);
    }

    // метод для вычисления аргумента комплексного числа в радианах
    public double Argument()
    {
        if (Real == 0 && Imaginary == 0)
            return 0;
        return Math.Atan2(Imaginary, Real);
    }

    // переопределение метода для строкового представления комплексного числа
    public override string ToString()
    {
        if (Imaginary >= 0)
            return $"{Real} + {Imaginary}i";
        else
            return $"{Real} - {Math.Abs(Imaginary)}i";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // текущее комплексное число, с которым работаем
        ComplexNumber currentNumber = new ComplexNumber(0, 0);
        // флаг для продолжения работы программы
        bool running = true;

        Console.WriteLine("калькулятор комплексных чисел");
        Console.WriteLine("текущее число: " + currentNumber);

        while (running)
        {
            DisplayMenu();
            Console.Write("выберите команду: ");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("неизвестная команда");
                continue;
            }

            char command = input[0];

            // обработка команд пользователя
            switch (command)
            {
                case '1': // создание нового комплексного числа
                    CreateNewComplexNumber(ref currentNumber);
                    break;

                case '2': // сложение
                    PerformOperation(ref currentNumber, ComplexNumber.Add, "сложения");
                    break;

                case '3': // вычитание
                    PerformOperation(ref currentNumber, ComplexNumber.Subtract, "вычитания");
                    break;

                case '4': // умножение
                    PerformOperation(ref currentNumber, ComplexNumber.Multiply, "умножения");
                    break;

                case '5': // деление
                    try
                    {
                        PerformOperation(ref currentNumber, ComplexNumber.Divide, "деления");
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine($"ошибка: {ex.Message}");
                    }
                    break;

                case '6': // вычисление модуля
                    Console.WriteLine($"модуль числа: {currentNumber.Magnitude():F4}");
                    break;

                case '7': // вычисление аргумента
                    Console.WriteLine($"аргумент числа: {currentNumber.Argument():F4} радиан");
                    break;

                case '8': // получение вещественной части
                    Console.WriteLine($"вещественная часть: {currentNumber.Real}");
                    break;

                case '9': // получение мнимой части
                    Console.WriteLine($"мнимая часть: {currentNumber.Imaginary}");
                    break;

                case '0': // вывод текущего числа
                    Console.WriteLine($"текущее число: {currentNumber}");
                    break;

                case 'q':
                case 'Q':
                    running = false;
                    Console.WriteLine("выход из программы...");
                    break;

                default:
                    Console.WriteLine("неизвестная команда");
                    break;
            }

            Console.WriteLine();
        }
    }

    // метод для отображения меню команд
    static void DisplayMenu()
    {
        Console.WriteLine("меню");
        Console.WriteLine("1 - создать новое комплексное число");
        Console.WriteLine("2 - сложение");
        Console.WriteLine("3 - вычитание");
        Console.WriteLine("4 - умножение");
        Console.WriteLine("5 - деление");
        Console.WriteLine("6 - модуль");
        Console.WriteLine("7 - аргумент");
        Console.WriteLine("8 - вещественная часть");
        Console.WriteLine("9 - мнимая часть");
        Console.WriteLine("0 - вывод текущего числа");
        Console.WriteLine("Q - выход");
    }

    // метод для создания нового комплексного числа
    static void CreateNewComplexNumber(ref ComplexNumber number)
    {
        try
        {
            Console.Write("введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());

            Console.Write("введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());

            number = new ComplexNumber(real, imaginary);
            Console.WriteLine($"создано новое число: {number}");
        }
        catch (FormatException)
        {
            Console.WriteLine("ошибка: введите корректное число");
        }
    }

    // метод для выполнения операций с комплексными числами
    static void PerformOperation(ref ComplexNumber current, Func<ComplexNumber, ComplexNumber, ComplexNumber> operation, string operationName)
    {
        try
        {
            Console.Write("введите вещественную часть второго числа: ");
            double real = double.Parse(Console.ReadLine());

            Console.Write("введите мнимую часть второго числа: ");
            double imaginary = double.Parse(Console.ReadLine());

            ComplexNumber secondNumber = new ComplexNumber(real, imaginary);
            ComplexNumber result = operation(current, secondNumber);

            Console.WriteLine($"результат {operationName}: {result}");
            // записываем результат в текущее число
            current = result;
        }
        catch (FormatException)
        {
            Console.WriteLine("ошибка: введите корректное число");
        }
    }
}