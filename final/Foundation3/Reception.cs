using System;

public class Reception : Event
{
    // Attributes
    private string _rsvpEmail;

    // Constructor
    public Reception(string title, string description, string date, string time, Address address, string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    // Methods
    public override string GetFullDetails()
    {
        return $"Event Type: Reception\n{GetStandardDetails()}\nRSVP Email: {_rsvpEmail}";
    }

    public override string GetShortDescription()
    {
        return $"[Reception] {GetTitle()} - {GetDate()}";
    }

}