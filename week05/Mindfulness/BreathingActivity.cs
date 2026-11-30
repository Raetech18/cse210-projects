using System;

public class BreathingActivity : Activity
{
    private int _breatheInSeconds;
    private int _breatheOutSeconds;

    public BreathingActivity() : base(
        "Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        _breatheInSeconds = 4;
        _breatheOutSeconds = 6;
    }

    public override void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < endTime)
        {
            Console.Write("Breathe in... ");
            ShowCountDown(_breatheInSeconds);
            Console.WriteLine();

            Console.Write("Now breathe out... ");
            ShowCountDown(_breatheOutSeconds);
            Console.WriteLine();
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}