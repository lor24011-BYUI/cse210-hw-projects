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
    public Address(string street, string city, string stateProvince, String country)
    {
        _street = street;
        _city = city;
        _stateProvince = stateProvince;
        _country = country;
    }

    // Methods
    public bool IsInUSA()
    {
        if (_country == "USA")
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


}