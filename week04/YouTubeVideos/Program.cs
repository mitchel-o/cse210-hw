using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video(
        "The Power of Discipline",
        "John Mwangi",
        600
        );

        video1.AddComment(new Comment("Mary", "Very inspiring video!"));
        video1.AddComment(new Comment("David", "I learned something new."));
        video1.AddComment(new Comment("Grace", "Keep up the good work."));

        Video video2 = new Video(
        "The Art of Public Speaking",
        "Jane Doe",
        900
        );
        
        video2.AddComment(new Comment("Alice", "Great tips for public speaking!"));
        video2.AddComment(new Comment("Bob", "I feel more confident now."));
        video2.AddComment(new Comment("Charlie", "Thanks for sharing this video."));

        Video video3 = new Video(
        "The Science of Happiness",
        "Dr. Smith",
        1200
        );
        
        video3.AddComment(new Comment("Emily", "This video made me smile."));
        video3.AddComment(new Comment("Jaymo", "I will definitely apply these techniques."));
        video3.AddComment(new Comment("Sophia", "I feel more positive after watching this."));

        Video video4 = new Video(
        "The Secrets of Effective Time Management",
        "Michael Johnson",
        800
        );
        
        video4.AddComment(new Comment("Liam", "This video is a game changer for my productivity."));
        video4.AddComment(new Comment("Olivia", "I will start implementing these strategies immediately."));
        video4.AddComment(new Comment("Noah", "I never realized how much time I was wasting before watching this."));

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
            Console.WriteLine();
        }

    }
}