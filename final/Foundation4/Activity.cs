using System;
using System.Collections.Generic;
using System.Diagnostics;
// Base Class
// Summary format: 03 Nov 2022 Running (30 min): Distance 4.8 km, Speed: 9.6 kph, Pace: 6.25 min per km
public abstract class StationaryBikes
{
    // Attributes

    private string _date;
    private int _lengthInMinutes;

    // Constructor
    public Activity(string date, int lengthInMinutes)
    {
        _date = date;
        _lengthInMinutes = lengthInMinutes;
    }
    
    // Getters and Setters

    public string GetDate => _date;
    public int GetLengthInMinutes => _lengthInMinutes;

    // Methods For Each Activity

    // Distance 
    public abstract double GetDistance();

    // Speed
    public abstract double GetSpeed();

    // Pace
    public abstract double GetPace();

    // Summary Getter
    public virtual string GetSummary();
    {
        return $"{_date} {GetType().Name} ({_lengthInMinutes} min) - Distance: {GetDistance():F2} Kmeters, Speed: {GetSpeed():F2} kmh, Pace: {GetPace():F2} min per km"; 
    }
}