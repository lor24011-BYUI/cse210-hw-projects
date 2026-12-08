using System;

public class OutdoorGathering : Event
{
    // Attributes
    private string _weatherForecast;

    // Constructor
    public OutdoorGathering(string title, string description, string date, string time, Address address, string weatherForecast) 
        : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    // Methods
    public override string GetFullDetails()
    {
        return $"Event Type: Outdoor Gathering\n{GetStandardDetails()}\nWeather Forecast: {_weatherForecast}";
    }

    public override string GetShortDescription()
    {
        return $"[Outdoor Gathering] {GetTitle()} - {GetDate()}";
    }
}