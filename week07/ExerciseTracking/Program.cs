using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // Create one instance of each activity
        activities.Add(new Running("03 Nov 2022", 30, 3.0));
        activities.Add(new Cycling("03 Nov 2022", 45, 12.0));
        activities.Add(new Swimming("03 Nov 2022", 60, 40)); // 40 laps

        // Display summary for each activity
        foreach (Activity act in activities)
        {
            Console.WriteLine(act.GetSummary());
        }
    }
}
