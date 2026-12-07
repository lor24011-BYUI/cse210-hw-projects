using System;
using System.Collections.Generic;

public class Products
{
    // Attributes
    private string _name;
    private string _productId;
    private double _pricePerUnit;
    private int _quantity;

    // Constructor
     public void Product(string name, string productId, double pricePerUnit, int quantity)
    {
        _name = name;
        _productId = productId;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    // Methods
     public double GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }

    public string GetPackingLine()
    {
        return $"{_name} (ID: {_productId})";
    }
}