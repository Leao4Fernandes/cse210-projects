using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private const int PointsPerLevel = 1000;

    private List<Goal> _goals;
    private int _score;
    private string[] _titles = { "Seeker", "Pilgrim", "Disciple", "Guardian", "Champion", "Eternal Hero" };

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = (Console.ReadLine() ?? "6").Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Goodbye! Keep going on your eternal quest.");
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        int pointsToNext = PointsPerLevel - _score % PointsPerLevel;

        Console.WriteLine();
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()} {GetTitle()} ({pointsToNext} points to the next level)");
        Console.WriteLine();
    }

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private string GetTitle()
    {
        // Levels above the last title keep the last title.
        int index = Math.Min(GetLevel(), _titles.Length) - 1;
        return _titles[index];
    }

    private void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    private void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a bad habit to stop)");
        int type = ReadNumber("Which type of goal would you like to create? ", 1, 4);

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");

        string pointsPrompt = "How many points is it worth? ";
        if (type == 4)
        {
            pointsPrompt = "How many points do you lose each time? ";
        }
        int points = ReadNumber(pointsPrompt, 1, 1000000);

        if (type == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == 3)
        {
            int target = ReadNumber("How many times must it be done to earn the bonus? ", 1, 1000000);
            int bonus = ReadNumber("What is the bonus for finishing it? ", 0, 1000000);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }

        Console.WriteLine("Goal created!");
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int number = ReadNumber("Which goal did you record? ", 1, _goals.Count);
        Goal goal = _goals[number - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("You have already completed that goal.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = goal.RecordEvent();

        // The score never goes below zero.
        _score = Math.Max(0, _score + earned);

        if (earned >= 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else
        {
            Console.WriteLine($"You lost {-earned} points. Don't give up, try again tomorrow!");
        }

        if (goal.IsComplete())
        {
            Console.WriteLine($"*** You completed \"{goal.GetName()}\"! ***");
        }

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now a level {GetLevel()} {GetTitle()}! ***");
        }
        else if (GetLevel() < oldLevel)
        {
            Console.WriteLine($"You dropped to level {GetLevel()} {GetTitle()}.");
        }
    }

    private void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved.");
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, that file could not be saved.");
        }
    }

    private void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int loadedScore = int.Parse(lines[0]);
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                loadedGoals.Add(CreateGoalFromString(lines[i]));
            }

            // Only replace the current goals once the whole file was read correctly.
            _score = loadedScore;
            _goals = loadedGoals;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, that file could not be loaded.");
        }
    }

    // Turns one saved line, such as "EternalGoal:Read|Read scriptures|100", back into a goal.
    private Goal CreateGoalFromString(string line)
    {
        string[] typeAndDetails = line.Split(":", 2);
        string type = typeAndDetails[0];
        string[] parts = typeAndDetails[1].Split("|");

        string name = parts[0];
        string description = parts[1];
        int points = int.Parse(parts[2]);

        switch (type)
        {
            case "SimpleGoal":
                return new SimpleGoal(name, description, points, bool.Parse(parts[3]));
            case "EternalGoal":
                return new EternalGoal(name, description, points);
            case "ChecklistGoal":
                return new ChecklistGoal(name, description, points,
                    int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]));
            case "NegativeGoal":
                return new NegativeGoal(name, description, points);
            default:
                throw new FormatException($"Unknown goal type: {type}");
        }
    }

    // Keeps asking until the user types something.
    private string ReadText(string prompt)
    {
        string text = "";

        while (text == "")
        {
            Console.Write(prompt);

            // The | character separates values in the saved file, so it is replaced here.
            text = (Console.ReadLine() ?? "").Trim().Replace("|", "/");
        }

        return text;
    }

    // Keeps asking until the user types a whole number in the range.
    private int ReadNumber(string prompt, int min, int max)
    {
        Console.Write(prompt);
        int number;

        while (!int.TryParse(Console.ReadLine(), out number) || number < min || number > max)
        {
            Console.Write($"Please enter a whole number from {min} to {max}: ");
        }

        return number;
    }
}
