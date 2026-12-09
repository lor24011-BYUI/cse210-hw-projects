using System;
using System.Collections.Generic;
using System.Diagnostics;

public class StationaryBikes : Activity
{
    // Attributes
    private double _speed;

    // Constructor
    public StationaryBikes(string date, int lengthInMinutes, double speed)
        : base(date, lengthInMinutes)
    {
        _speed = speed;
    }

    // Methods
    
    public override double GetDistance()
    {
        return (_speed * GetLengthInMinutes()) / 60.0;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60.0 / _speed;
    }


}