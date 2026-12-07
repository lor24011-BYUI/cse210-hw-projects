using System;
using System.Collections.Generic;

public class Comment
{
    // Attributes
    private string _name;
    private string _text;

    // Methods
    public Comment(string name, string text)
    {
        _name = name;
        _text = text;
    }

    public void Display()
    {
        Console.WriteLine($"Name: {_name} Text: {_text}");
    }
    
}