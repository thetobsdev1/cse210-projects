using System;

namespace EternalQuest
{
    class Program
    {
        static void Main(string[] args)
        {
            GoalManager gm = new GoalManager();
            bool quit = false;

            Console.WriteLine("Welcome to Eternal Quest!");

            while (!quit)
            {
                Console.WriteLine();
                Console.WriteLine("Menu Options:");
                Console.WriteLine("1. Create New Goal");
                Console.WriteLine("2. List Goals");
                Console.WriteLine("3. Save Goals");
                Console.WriteLine("4. Load Goals");
                Console.WriteLine("5. Record Event (complete a goal)");
                Console.WriteLine("6. Show Score");
                Console.WriteLine("7. Quit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateGoalMenu(gm);
                        break;
                    case "2":
                        gm.ShowGoals();
                        break;
                    case "3":
                        Console.Write("Enter filename to save (e.g. save.txt): ");
                        string saveFile = Console.ReadLine();
                        gm.Save(saveFile);
                        break;
                    case "4":
                        Console.Write("Enter filename to load (e.g. save.txt): ");
                        string loadFile = Console.ReadLine();
                        gm.Load(loadFile);
                        break;
                    case "5":
                        gm.ShowGoals();
                        Console.Write("Enter the number of the goal you completed: ");
                        if (int.TryParse(Console.ReadLine(), out int index))
                        {
                            gm.RecordEvent(index - 1);
                        }
                        else
                        {
                            Console.WriteLine("Invalid number.");
                        }
                        break;
                    case "6":
                        Console.WriteLine($"Your score: {gm.GetScore()}");
                        break;
                    case "7":
                        quit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }

            Console.WriteLine("Thanks for using Eternal Quest. Goodbye!");
        }

        static void CreateGoalMenu(GoalManager gm)
        {
            Console.WriteLine("Select goal type:");
            Console.WriteLine("1. Simple Goal (complete once)");
            Console.WriteLine("2. Eternal Goal (repeatable)");
            Console.WriteLine("3. Checklist Goal (requires repeated completions and bonus)");
            Console.Write("Choice: ");
            string type = Console.ReadLine();

            Console.Write("Title: ");
            string title = Console.ReadLine();
            Console.Write("Description: ");
            string desc = Console.ReadLine();
            Console.Write("Points for accomplishing (integer): ");
            int points = int.Parse(Console.ReadLine());

            switch (type)
            {
                case "1":
                    gm.AddGoal(new SimpleGoal(title, desc, points));
                    Console.WriteLine("Simple goal created.");
                    break;
                case "2":
                    gm.AddGoal(new EternalGoal(title, desc, points));
                    Console.WriteLine("Eternal goal created.");
                    break;
                case "3":
                    Console.Write("How many times required to complete? ");
                    int required = int.Parse(Console.ReadLine());
                    Console.Write("Bonus points on completion: ");
                    int bonus = int.Parse(Console.ReadLine());
                    gm.AddGoal(new ChecklistGoal(title, desc, points, required, bonus));
                    Console.WriteLine("Checklist goal created.");
                    break;
                default:
                    Console.WriteLine("Unknown goal type.");
                    break;
            }
        }
    }
}
