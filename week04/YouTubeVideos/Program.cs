using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("How to Trade Forex", "FX Mentor", 600);
        Video video2 = new Video("How to Cook Jollof Rice", "Naija Kitchen", 450);
        Video video3 = new Video("C# Tutorial for Beginners", "CodeMaster", 900);

        video1.AddComment(new Comment("David", "This helped my trading!"));
        video1.AddComment(new Comment("Tobi", "I learned a lot."));
        video1.AddComment(new Comment("Sarah", "Very clear explanation."));

        video2.AddComment(new Comment("Joy", "I love this recipe!"));
        video2.AddComment(new Comment("Tunde", "Looks delicious."));
        video2.AddComment(new Comment("Kemi", "I will try this tonight."));

        video3.AddComment(new Comment("James", "C# makes sense now."));
        video3.AddComment(new Comment("Helen", "Thanks for the tutorial!"));
        video3.AddComment(new Comment("Victor", "Please make more videos."));

        List<Video> videos = new List<Video> { video1, video2, video3 };

        foreach (var video in videos)
        {
            video.DisplayVideoInfo();
        }
    }
}
