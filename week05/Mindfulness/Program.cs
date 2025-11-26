using System;

/*
 * EXTRA CREDIT ADDED:
 * - Logging: program records number of completed activities.
 * - Ensures no prompt repeats in the same session for listing & reflection.
 */

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                BreathingActivity b = new BreathingActivity();
                b.Run();
            }
            else if (choice == 2)
            {
                ReflectionActivity r = new ReflectionActivity();
                r.Run();
            }
            else if (choice == 3)
            {
                ListingActivity l = new ListingActivity();
                l.Run();
            }
        }

        Console.WriteLine("\nThank you for using the Mindfulness Program!");
    }
}
