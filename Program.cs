using System;

class Program
{
    // Верните true, если n чётное, и false, если нечётное
    static bool IsEven(int n)
    {
        // TODO: напишите решение здесь
        return n % 2 == 0;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check(15, false);
        Check(44, true);
        Check(0, true);
        Check(-7, false);
        Check(-10, true);
    }

    static void Check(int n, bool expected)
    {
        bool result = IsEven(n);
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"n = {n}: получено {result}, ожидалось {expected} - {status}");
    }
}
