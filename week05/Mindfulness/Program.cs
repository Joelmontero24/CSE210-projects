using System;
using System.Collections.Generic;
using System.Threading;

// For exceeding Requirements I added session activity tracking in Activity.cs
//   to log how many times each activity is completed and display a summary upon quitting.

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathingActivity = new BreathingActivity(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing."
        );

        List<string> reflectionPrompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        List<string> reflectionQuestions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };

        ReflectionActivity reflectionActivity = new ReflectionActivity(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.",
            reflectionPrompts,
            reflectionQuestions
        );

        List<string> listingPrompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };

        ListingActivity listingActivity = new ListingActivity(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.",
            listingPrompts
        );

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    breathingActivity.Run();
                    break;
                case "2":
                    reflectionActivity.Run();
                    break;
                case "3":
                    listingActivity.Run();
                    break;
                case "4":
                    Console.WriteLine();
                    Console.WriteLine("Session Activity Log:");
                    Console.WriteLine($"  {breathingActivity.GetCompletionCount()} time(s) - Breathing Activity");
                    Console.WriteLine($"  {reflectionActivity.GetCompletionCount()} time(s) - Reflection Activity");
                    Console.WriteLine($"  {listingActivity.GetCompletionCount()} time(s) - Listing Activity");
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to exit...");
                    Console.ReadLine();
                    return;
                default:
                    Console.WriteLine("Please select a valid option (1-4).");
                    Thread.Sleep(1500);
                    break;
            }
        }
    }
}