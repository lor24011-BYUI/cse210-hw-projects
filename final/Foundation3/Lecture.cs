using System;

public class Lecture : Event
{
    // Attributes
    private string _speaker;
    private int _capacity;

    // Constructor
    public Lecture(string title, string description, string date, string time, Address address, string speaker, int capacity)
        : base(title, description, date, time , address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    // Methods
    public override string GetFullDetails()
    {
        return $"Event Type: Lecture\n{GetStandardDetails()}\nSpeaker: {_speaker}\nMax Capacity: {_capacity} attendees";
    }
    public override string GetShortDescription()
    {
        return $"[Lecture] {GetTitle()} - {GetDate()}";
    }
}