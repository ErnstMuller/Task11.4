using System;


class Program
{
    static void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);
            if (i < array.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine();
    }

    static int[] GetPartialSums(int[] array)
    {
        int[] partialSums = new int[array.Length];
        int sum = 0;

        for (int i = 0; i < array.Length; i++)
        {
            sum += array[i];
            partialSums[i] = sum;
        }

        return partialSums;
    }

    static void Main()
    {
        int n = 10;
        int[] triangularNumbers = new int[n];
        triangularNumbers[0] = 1;
        for (int i = 1; i < n; i++)
        {
            triangularNumbers[i] = triangularNumbers[i - 1] + i + 1;
        }

        Console.WriteLine("Исходный массив:");
        PrintArray(triangularNumbers);

        int[] partialSums = GetPartialSums(triangularNumbers);

        Console.WriteLine("Массив частичных сумм:");
        PrintArray(partialSums);
    }
}