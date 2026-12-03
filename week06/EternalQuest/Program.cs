
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        int choice = 0;

        while (choice != 7)
        {
            Console.WriteLine("\n===== ETERNAL QUEST =====");
            Console.WriteLine("1. Display Score");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Create New Goal");
            Console.WriteLine("4. Record Goal Event");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("Select an option: ");

            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 1:
                    manager.DisplayScore();
                    DisplayLevel(manager.GetScore());
                    break;

                case 2:
                    manager.DisplayGoals();
                    break;

                case 3:
                    CreateGoal(manager);
                    break;

                case 4:
                    RecordGoal(manager);
                    break;

                case 5:
                    manager.SaveGoals("goals.txt");
                    Console.WriteLine("Goals saved!");
                    break;

                case 6:
                    manager.LoadGoals("goals.txt");
                    break;

                case 7:
                    Console.WriteLine("Keep pursuing your eternal quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select goal type: ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        Console.Write("Enter points: ");
        int points = int.Parse(Console.ReadLine());

        Goal goal = null;

        if (type == 1)
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == 2)
        {
            goal = new EternalGoal(name, description, points);
        }
        else if (type == 3)
        {
            Console.Write("Enter target number: ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("Enter bonus points: ");
            int bonus = int.Parse(Console.ReadLine());

            goal = new ChecklistGoal(name, description, points, target, bonus);

        }

        if (goal != null)
        {
            manager.AddGoal(goal);
            Console.WriteLine("Goal created successfully!");
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }
    
    static void RecordGoal(GoalManager manager)
    {
        manager.DisplayGoals();

        Console.Write("\nWhich goal did you accomplish? ");

        int choice = int.Parse(Console.ReadLine());

        manager.RecordEvent(choice - 1);
    }
    
    static void DisplayLevel(int score)
    {
        // CREATIVE FEATURE:
        // Added a level progression system to reward users
        // as they accumulate points on their Eternal Quest.

        string level;

        if (score < 500)
        {
            level = "Beginner";
        }
        else if (score < 1000)
        {
            level = "Apprentice";
        }
        else if (score < 2000)
        {
            level = "Achiever";
        }
        else if (score < 4000)
        {
            level = "Champion";
        }
        else
        {
            level = "Eternal Legend";
        }

        Console.WriteLine($"Your current level: {level}");
    }
}
