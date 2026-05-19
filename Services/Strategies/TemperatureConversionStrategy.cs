using System;
using System.Collections.Generic;

namespace UnitConverter.Api.Services.Strategies;

public class TemperatureConversionStrategy : IConversionStrategy
{
    private readonly HashSet<string> _supportedUnits = new(StringComparer.OrdinalIgnoreCase) 
    { 
        "celsius", "c", "fahrenheit", "f", "kelvin", "k" 
    };

    public bool CanConvert(string fromUnit, string toUnit)
    {
        return _supportedUnits.Contains(fromUnit) && _supportedUnits.Contains(toUnit);
    }

    public double Convert(double value, string fromUnit, string toUnit)
    {
        // Normalize unit names
        string from = NormalizeUnit(fromUnit);
        string to = NormalizeUnit(toUnit);

        if (from == to) return value;

        // Convert from source to Celsius (Base)
        double celsiusValue = from switch
        {
            "f" => (value - 32) * 5.0 / 9.0,
            "k" => value - 273.15,
            _ => value
        };

        // Convert from Celsius to Target
        return to switch
        {
            "f" => (celsiusValue * 9.0 / 5.0) + 32,
            "k" => celsiusValue + 273.15,
            _ => celsiusValue
        };
    }

    private string NormalizeUnit(string unit) => 
        unit.ToLower().StartsWith("f") ? "f" : 
        unit.ToLower().StartsWith("c") ? "c" : "k";
}