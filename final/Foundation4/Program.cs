using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // List of Activities
        List<Activity> activities = new List<Activity>();

        // Add each activity
        activities.Add(new Running("03 Nov 2026", 30, 3.0));
        activities.Add(new StationaryBikes("04 Nov 2026", 45, 15.0)); 
        activities.Add(new Swimming("05 Nov 2026", 40, 20));

        // Title and iterate through list
        Console.WriteLine("Exercise Summary");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
        Console.WriteLine();
    }
}