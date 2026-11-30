using System;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private int _completionCount;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
        _completionCount = 0;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public int GetCompletionCount()
    {
        return _completionCount;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int seconds) && seconds > 0)
            {
                _duration = seconds;
                break;
            }

            Console.WriteLine("Please enter a positive whole number of seconds.");
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        _completionCount++;

        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(3);
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);

            string text = i.ToString();
            for (int j = 0; j < text.Length; j++)
            {
                Console.Write("\b \b");
            }
        }
    }

    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            string frame = frames[index % frames.Length];
            Console.Write(frame);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index++;
        }
    }
}