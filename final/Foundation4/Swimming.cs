using System;
using System.Collections.Generic;
using System.Diagnostics;

public class Swimming : Activity
{
    // Attributes
    private int _laps;

    // Constructor
    public Swimming(string date, int lengthInMinutes, int laps)
        : base(date, lengthInMinutes)
    {
        _laps = laps;
    }

    // Methods

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLengthInMinutes()) * 60;
    }
    
    public override double GetPace()
    {
        return GetLengthInMinutes() / GetDistance();
    }
}