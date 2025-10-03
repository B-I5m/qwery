using System;

namespace Task4;

public class Car
{
public string _brand { get; set; }
public string _model { get; set; }
public int _year { get; set; }
    public Car(string brand, string model)
    {
        _brand = brand;
        _model = model;
     }
    public string Drive()
    {
        return $"{_brand} {_model} is driving.";
     }
}
