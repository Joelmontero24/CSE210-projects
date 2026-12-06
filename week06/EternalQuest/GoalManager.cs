using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private const int PointsPerLevel = 500;
    private const int StreakMilestone = 3;
    private const int StreakBonusPoints = 50;

    private List<Goal> _goals;
    private int _score;
    private int _streakCount;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _streakCount = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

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
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter a number from 1 to 6.");
                    break;
            }
        }
    }

    public int GetLevel(int score)
    {
        return score < 0 ? 1 : (score / PointsPerLevel) + 1;
    }

    public string GetRankTitle(int level)
    {
        return level switch
        {
            1 => "Novice Seeker",
            2 => "Trailblazer",
            3 => "Quest Warden",
            4 => "Realm Champion",
            _ => "Eternal Legend"
        };
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel(_score);
        string title = GetRankTitle(level);
        int pointsIntoLevel = Math.Max(0, _score) % PointsPerLevel;
        int pointsToNextLevel = PointsPerLevel - pointsIntoLevel;

        Console.WriteLine($"You have {_score} points | Level {level} ({title}) | Streak: {_streakCount} | {pointsToNextLevel} pts to next level");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string typeChoice = Console.ReadLine()?.Trim() ?? "";
        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        int points = ReadInt("What is the amount of points associated with this goal? ");

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        ListGoalNames();
        int goalNumber = ReadInt("Which goal did you accomplish? ");
        int index = goalNumber - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        int previousLevel = GetLevel(_score);
        Goal selectedGoal = _goals[index];
        int earnedPoints = selectedGoal.RecordEvent();

        int streakBonus = 0;
        if (earnedPoints > 0)
        {
            _streakCount++;
            if (_streakCount % StreakMilestone == 0)
            {
                streakBonus = StreakBonusPoints;
                Console.WriteLine($"Streak Bonus! {_streakCount} recorded events in a row earns +{streakBonus} bonus points!");
            }
        }
        else
        {
            Console.WriteLine("No new points awarded (goal may already be complete).");
        }

        int totalAwarded = earnedPoints + streakBonus;
        _score += totalAwarded;

        Console.WriteLine($"Congratulations! You have earned {totalAwarded} points!");
        Console.WriteLine($"You now have {_score} points.");

        int newLevel = GetLevel(_score);
        if (newLevel > previousLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}: {GetRankTitle(newLevel)}! ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine($"File '{filename}' was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        if (!int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("Could not read score from the first line of the file.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] typeAndData = line.Split(":", 2);
            if (typeAndData.Length < 2)
            {
                Console.WriteLine($"Skipping malformed line: {line}");
                continue;
            }

            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split(",");

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);
                loadedGoals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (goalType == "EternalGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                loadedGoals.Add(new EternalGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int bonus = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                loadedGoals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;
        _streakCount = 0;
        Console.WriteLine($"Loaded {_goals.Count} goals from {filename}.");
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}