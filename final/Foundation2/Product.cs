using System;
using System.Collections.Generic;

public class Product
{
    // Attributes
    private string _name;
    private string _productId;
    private double _pricePerUnit;
    private int _quantity;

    // Constructor
     public Product(string name, string productId, double pricePerUnit, int quantity)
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

    // Getters and setters

    // Name
    public string GetName()
    {
        return _name;
    }
    public void SetName(string name)
    {
        _name = name;
    }

    // Packing ID
    public string GetPackingId()
    {
        return $"{_name} (ID: {_productId})";
    }
    public void SetProductId(string productId)
    {
        _productId = productId;
    }

    // Price Per Unit
    public double GetPricePerUnit()
    {
        return _pricePerUnit;
    }
    public void SetPricePerUnit(double price)
    {
        _pricePerUnit = price;
    }

    // Quantity
    public int GetQuantity()
    {
        return _quantity;
    }
    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }
}