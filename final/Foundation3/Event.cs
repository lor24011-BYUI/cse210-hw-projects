using System;

public class Event
{
    // Attributes
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    // Constructor
    public Event(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    // Methods
    
    //Standard Detail
    public string GetStandardDetails()
    {
        return $"Title: {_title}\nDescription: {_description}\nDate: {_date} @ {_time}\nAddress: {_address.GetFormattedAddress()}";
    }
    // Full Details
    public virtual string GetFullDetails()
    {
        return $"Event Type: General Event\n{GetStandardDetails()}";
    }

    // Short Description
    public virtual string GetShortDescription()
    {
        return $"[General Event] {_title} - {_date}";
    }
    // Getters and Setters

    // Title
    public string GetTitle()
    {
        return _title;
    }
    public void SetTitle(string title)
    {
        _title = title;
    }

    // Date
    public string GetDate()
    {
        return _date;
    }
    public void SetDate(string date)
    {
        _date = date;
    }
}