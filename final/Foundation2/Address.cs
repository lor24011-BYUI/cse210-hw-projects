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
    public bool IsInUSA()
    {
        if (_country == "USA"  || _country == "US" || _country == "United States" )
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetFormatedAddress()
    {
        return $"{_street}\n{_city}, {_stateProvince}\n{_country}";
    }

    // Getters and Setters

    //street

    public string GetStreetAddress()
    {
        return _street;
    }
    public void SetStreetAddress(string street)
    {
        _street = street;
    }

    //City
    public string GetCity()
    {
        return _city;
    }
    public void SetCity(string city)
    {
        _city = city;
    }

    //StateProvince
    public string GetStateProvince()
    {
        return _stateProvince;
    }
    public void SetStateProvince(string stateProvince)
    {
        _stateProvince = stateProvince;
    }

    //Country
    public string GetCountry()
    {
        return _country;
    }
    public void SetCountry(string country)
    {
        _country = country;
    }


}