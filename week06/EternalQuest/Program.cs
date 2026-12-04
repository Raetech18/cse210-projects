/*
 * EXCEEDING REQUIREMENTS
 * 1. Leveling system: every 1000 points raises your level, and each level has
 *    a fun title (from "Novice Seeker" up to "Eternal Champion"). A level-up
 *    message is shown when you cross a threshold.
 * 2. NegativeGoal class: a "bad habit" goal that subtracts points each time it
 *    is recorded (score never drops below 0).
 * 3. Save/load supports all four goal types, including checklist progress
 *    and completed simple goals.
 * 4. Input validation: numeric prompts keep asking until a valid number is given.
 */
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}