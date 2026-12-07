using System;
using System.Collections.Generic;

public class Address
{
    // Attributes
    private string _street;
    private string _city;
    private string _stateProvince;
    private string _country;

    // Constructor
    public Address(string street, string city, string stateProvince, string country)
    {
        _street = street;
        _city = city;
        _stateProvince = stateProvince;
        _country = country;
    }

    // Methods

    public string GetFormattedAddress()
    {
        return $"Street: {_street}\nCity: {_city} State/Province: {_stateProvince} Country: {_country}";
    }

    // Getters and Setters
    // N / A
}