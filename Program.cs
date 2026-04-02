using System;

class Program
{
    static void Main()
    {
        // =========================
        // Section 1: Data Types
        // =========================
        Console.WriteLine("=== Data Types ===");

        int myInt = 10;
        double myDouble = 5.75;
        char myChar = 'A';
        bool myBool = true;
        string myString = "Hello, C#";

        Console.WriteLine($"Int: {myInt}");
        Console.WriteLine($"Double: {myDouble}");
        Console.WriteLine($"Char: {myChar}");
        Console.WriteLine($"Bool: {myBool}");
        Console.WriteLine($"String: {myString}");

        // =========================
        // Type Conversion
        // =========================
        Console.WriteLine("\n=== Type Conversion ===");

        double d = 9.78;
        int convertedInt = (int)d; 
        // Explicit casting: decimal part is truncated

        string numberString = "123";
        int parsedInt = int.Parse(numberString); 
        // Converts string to int (must be valid number)

        Console.WriteLine($"Double to Int: {convertedInt}");
        Console.WriteLine($"String to Int: {parsedInt}");

        // =========================
        // Section 2: Operators
        // =========================
        Console.WriteLine("\n=== Arithmetic Operations ===");

        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Addition: {num1 + num2}");
        Console.WriteLine($"Subtraction: {num1 - num2}");
        Console.WriteLine($"Multiplication: {num1 * num2}");
        Console.WriteLine($"Division: {num1 / num2}");
        Console.WriteLine($"Modulus: {num1 % num2}");

        // =========================
        // Comparison & Logical Operators
        // =========================
        Console.WriteLine("\n=== Comparison & Logical Operators ===");

        if (num1 > num2)
        {
            Console.WriteLine("First number is greater than second.");
        }

        if (num1 == num2)
        {
            Console.WriteLine("Both numbers are equal.");
        }

        // Example using logical operators
        if (num1 > 0 && num2 > 0)
        {
            Console.WriteLine("Both numbers are positive.");
        }

        if (num1 < 0 || num2 < 0)
        {
            Console.WriteLine("At least one number is negative.");
        }

        // =========================
        // Section 3: Control Flow
        // =========================

        // If-Else
        Console.WriteLine("\n=== If-Else ===");

        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number > 0)
            Console.WriteLine("Positive");
        else if (number < 0)
            Console.WriteLine("Negative");
        else
            Console.WriteLine("Zero");

        // Switch Statement
        Console.WriteLine("\n=== Switch Statement ===");

        Console.Write("Enter a number (1-7): ");
        int day = Convert.ToInt32(Console.ReadLine());

        switch (day)
        {
            case 1: Console.WriteLine("Monday"); break;
            case 2: Console.WriteLine("Tuesday"); break;
            case 3: Console.WriteLine("Wednesday"); break;
            case 4: Console.WriteLine("Thursday"); break;
            case 5: Console.WriteLine("Friday"); break;
            case 6: Console.WriteLine("Saturday"); break;
            case 7: Console.WriteLine("Sunday"); break;
            default: Console.WriteLine("Invalid input"); break;
        }

        // Loops
        Console.WriteLine("\n=== For Loop ===");
        for (int i = 1; i <= 10; i++)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine("\n=== While Loop ===");
        int j = 10;
        while (j >= 1)
        {
            Console.Write(j + " ");
            j--;
        }

        Console.WriteLine("\n=== Do-While Loop ===");
        int input;
        do
        {
            Console.Write("Enter a number greater than 0: ");
            input = Convert.ToInt32(Console.ReadLine());
        } while (input <= 0);

        // =========================
        // Section 4: Methods
        // =========================

        Console.WriteLine("\n=== Methods ===");

        // Method without parameters
        Greet();

        // Method with parameters
        int sum = Add(5, 3);
        Console.WriteLine($"Sum: {sum}");

        // Method with return type
        bool isEven = IsEven(4);
        Console.WriteLine($"Is 4 even? {isEven}");

        // Method Overloading
        Console.WriteLine($"Multiply int: {Multiply(2, 3)}");
        Console.WriteLine($"Multiply double: {Multiply(2.5, 3.5)}");

        // =========================
        // Bonus: Simple Calculator
        // =========================
        Console.WriteLine("\n=== Simple Calculator ===");

        Console.Write("Enter first number: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose operation (+, -, *, /): ");
        char op = Convert.ToChar(Console.ReadLine());

        double result = Calculate(a, b, op);
        Console.WriteLine($"Result: {result}");
    }

    // Method without parameters
    static void Greet()
    {
        Console.WriteLine("Welcome to C# Programming!");
    }

    // Method with parameters
    static int Add(int a, int b)
    {
        return a + b;
    }

    // Method with return type
    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    // Method Overloading
    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }

    // Calculator Method
    static double Calculate(double a, double b, char op)
    {
        switch (op)
        {
            case '+': return a + b;
            case '-': return a - b;
            case '*': return a * b;
            case '/':
                if (b != 0)
                    return a / b;
                else
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return 0;
                }
            default:
                Console.WriteLine("Invalid operator");
                return 0;
        }
    }
}
