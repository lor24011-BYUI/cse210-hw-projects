using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        // Video Object
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("C# Object-Oriented Programming Tutorial", "TechWithTim", 600);
        video1.AddComment(new Comment("Alice", "Great explanation of abstraction!"));
        video1.AddComment(new Comment("Bob", "This helped me pass my CSE 210 assignment."));
        video1.AddComment(new Comment("Charlie", "Can you cover inheritance next?"));
        video1.AddComment(new Comment("Diana", "Clear and easy to follow. Thanks!"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 10 C# Tips for Beginners", "CodeBeauty", 450);
        video2.AddComment(new Comment("Ethan", "Tip #3 saved me hours of debugging!"));
        video2.AddComment(new Comment("Fiona", "I love the clean formatting tips."));
        video2.AddComment(new Comment("George", "Super helpful video. Subscribed!"));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Building a Console App in .NET", "DevLeader", 900);
        video3.AddComment(new Comment("Hannah", "The step-by-step walkthrough was excellent."));
        video3.AddComment(new Comment("Ian", "Nice structure and clean class design.")); 
        video3.AddComment(new Comment("Julia", "Looking forward to part 2!")); 
        video3.AddComment(new Comment("Kevin", "Awesome content as always.")); 
        videos.Add(video3);
        
        // Display each video and comments
        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}