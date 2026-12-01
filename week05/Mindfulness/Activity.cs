using System;
using System.Threading;
using System.Collections.Generic;
public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void SetDuration(int duration)
    {
        _duration = duration;
    }

    public int GetDuration()
    {
        return _duration;
    }
    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");
        int duration = int.Parse(Console.ReadLine());

        SetDuration(duration);

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }
    public void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string>()
        {
            "|", "/", "-", "\\"
        };

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        int i = 0;

        while (DateTime.Now < endTime)
        {
            string symbol = animation[i];
            Console.Write(symbol);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;

            if (i >= animation.Count)
            {
                i = 0;
            }
        }
    }
    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good job! You have completed another great activity!");

        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_name} for {GetDuration()} seconds.");

        ShowSpinner(3);
    }
}