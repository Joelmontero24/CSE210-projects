using System;

// For Exceeding Requirements I added a Quest Level & Rank System: Calculates the player's level (every 500 points),
//  title (Novice Seeker up to Eternal Legend), progress toward the next level,
//   and displays a level-up celebration when crossing a threshold.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}