using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 15, 12, 14, 9, 15, 16 };

        Console.WriteLine("Початковий масив:");
        PrintArray(numbers);

        Console.WriteLine($"Мінімальний елемент: {FindMin(numbers)}");
        Console.WriteLine($"Максимальний елемент: {FindMax(numbers)}");
    }

    static void PrintArray(int[] arr)
    {
        foreach (int item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    static int FindMin(int[] arr)
    {
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min) min = arr[i];
        }
        return min;
    }

    static int FindMax(int[] arr)
    {
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max) max = arr[i];
        }
        return max;
    }
}
