using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private static readonly string[] _titles =
    {
        "Novice Seeker", "Faithful Follower", "Diligent Disciple",
        "Valiant Achiever", "Ninja Unicorn", "Eternal Champion"
    };

    public void Start()
    {
        string choice = "";
        while (choice != "7")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. List Goal Names");
            Console.WriteLine("  7. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": ListGoalNames(); break;
                case "7": Console.WriteLine("Keep going on your Eternal Quest!"); break;
                default: Console.WriteLine("Please choose 1-7."); break;
            }
        }
    }

    private int GetLevel() => Math.Max(1, _score / 1000 + 1);

    private string GetTitle()
    {
        int index = Math.Min(GetLevel() - 1, _titles.Length - 1);
        return _titles[index];
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()}: {GetTitle()}");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }
        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        int points = AskInt("What is the amount of points associated with this goal? ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = AskInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = AskInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
            default:
                Console.WriteLine("Unknown goal type.");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first.");
            return;
        }
        ListGoalNames();
        int choice = AskInt("Which goal did you accomplish? ");
        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = _goals[choice - 1].RecordEvent();
        _score = Math.Max(0, _score + earned);

        if (earned > 0)
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        else if (earned < 0)
            Console.WriteLine($"Oh no! You lost {-earned} points. Tomorrow is a new day!");
        else
            Console.WriteLine("That goal is already complete - no more points.");

        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > oldLevel)
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetTitle()}! ***");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] p = lines[i].Split('|');
            switch (p[0])
            {
                case "SimpleGoal":
                    _goals.Add(new SimpleGoal(p[1], p[2], int.Parse(p[3]), bool.Parse(p[4])));
                    break;
                case "EternalGoal":
                    _goals.Add(new EternalGoal(p[1], p[2], int.Parse(p[3])));
                    break;
                case "ChecklistGoal":
                    _goals.Add(new ChecklistGoal(p[1], p[2], int.Parse(p[3]),
                        int.Parse(p[5]), int.Parse(p[4]), int.Parse(p[6])));
                    break;
                case "NegativeGoal":
                    _goals.Add(new NegativeGoal(p[1], p[2], int.Parse(p[3])));
                    break;
            }
        }
        Console.WriteLine("Goals loaded.");
    }

    private int AskInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)) return value;
            Console.WriteLine("Please enter a whole number.");
        }
    }
}