using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
               "This activity will help you relax by guiding you through slow breathing.\nClear your mind and focus on your breathing.")
    {}

    public void Run()
    {
        DisplayStartMessage();

        int duration = GetDuration();
        int elapsed = 0;

        while (elapsed < duration)
        {
            Console.Write("\nBreathe in... ");
            ShowCountdown(4);
            elapsed += 4;

            if (elapsed >= duration) break;

            Console.Write("\nBreathe out... ");
            ShowCountdown(4);
            elapsed += 4;
        }

        DisplayEndMessage();
    }
}
