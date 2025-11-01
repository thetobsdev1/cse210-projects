using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Create a new list to store numbers
        List<int> numbers = new List<int>();

        Console.WriteLine("Enter a list of numbers, type 0 when finished.");

        // Data input loop
        while (true)
        {
            Console.Write("Enter number: ");
            int userInput = int.Parse(Console.ReadLine());

            if (userInput == 0)
            {
                break; // Stop loop if user enters 0
            }

            numbers.Add(userInput);
        }

        // Core Requirements
        int sum = 0;
        foreach (int number in numbers)
        {
            sum += number;
        }

        double average = (double)sum / numbers.Count;

        int max = numbers[0];
        foreach (int number in numbers)
        {
            if (number > max)
            {
                max = number;
            }
        }

        Console.WriteLine($"The sum is: {sum}");
        Console.WriteLine($"The average is: {average}");
        Console.WriteLine($"The largest number is: {max}");

        // Stretch Challenge: Smallest positive number
        int smallestPositive = int.MaxValue;
        foreach (int number in numbers)
        {
            if (number > 0 && number < smallestPositive)
            {
                smallestPositive = number;
            }
        }

        // Only print smallest positive if one exists
        if (smallestPositive != int.MaxValue)
        {
            Console.WriteLine($"The smallest positive number is: {smallestPositive}");
        }

        // Stretch Challenge: Sorted list
        numbers.Sort();
        Console.WriteLine("The sorted lists is:");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}
