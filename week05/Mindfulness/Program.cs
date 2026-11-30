using System;
using System.Collections.Generic;

// EXCEEDING THE REQUIREMENTS
// 1. No repeated prompts/questions: the RandomPicker class shuffles through every
//    prompt and question before any of them is shown a second time (used by the
//    Reflecting and Listing activities).
// 2. Saving and loading a log file: the ActivityLog class counts how many times
//    each activity was completed and the total seconds spent. It is saved to
//    activity_log.txt after every session, loaded when the program starts, and
//    can be viewed from the menu (option 4).

class Program
{
    static void Main(string[] args)
    {
        ActivityLog log = new ActivityLog("activity_log.txt");
        log.Load();

        List<Activity> activities = new List<Activity>
        {
            new BreathingActivity(),
            new ReflectingActivity(),
            new ListingActivity()
        };

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            if (choice == "1" || choice == "2" || choice == "3")
            {
                Activity activity = activities[int.Parse(choice) - 1];
                activity.Run();
                log.Record(activity.GetName(), activity.GetDuration());
                log.Save();
            }
            else if (choice == "4")
            {
                Console.Clear();
                log.Display();
                Console.WriteLine();
                Console.Write("Press enter to return to the menu.");
                Console.ReadLine();
            }
            else if (choice == "5")
            {
                running = false;
            }
        }
    }
}