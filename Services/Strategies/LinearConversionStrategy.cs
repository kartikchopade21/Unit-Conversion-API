using System;
using System.Collections.Generic;

namespace UnitConverter.Api.Services.Strategies;

public class LinearConversionStrategy : IConversionStrategy
{
    // Separate dictionaries so we don't mix Length and Mass!
    private readonly Dictionary<string, double> _lengthFactors = new(StringComparer.OrdinalIgnoreCase)
    {
        { "meter", 1.0 }, { "meters", 1.0 },
        { "centimeter", 0.01 }, { "centimeters", 0.01 },
        { "millimeter", 0.001 }, { "millimeters", 0.001 },
        { "kilometer", 1000.0 }, { "kilometers", 1000.0 }, // Plurals are now fully supported
        { "foot", 0.3048 }, { "feet", 0.3048 },
        { "inch", 0.0254 }, { "inches", 0.0254 },
        { "mile", 1609.34 }, { "miles", 1609.34 }
    };

    private readonly Dictionary<string, double> _weightFactors = new(StringComparer.OrdinalIgnoreCase)
    {
        { "kilogram", 1.0 }, { "kilograms", 1.0 },
        { "gram", 0.001 }, { "grams", 0.001 },
        { "pound", 0.453592 }, { "pounds", 0.453592 },
        { "ounce", 0.0283495 }, { "ounces", 0.0283495 }
    };

    public bool CanConvert(string fromUnit, string toUnit)
    {
        // Only return true if BOTH units are in the Length dictionary, OR BOTH are in the Weight dictionary
        return (_lengthFactors.ContainsKey(fromUnit) && _lengthFactors.ContainsKey(toUnit)) ||
               (_weightFactors.ContainsKey(fromUnit) && _weightFactors.ContainsKey(toUnit));
    }

    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (_lengthFactors.ContainsKey(fromUnit) && _lengthFactors.ContainsKey(toUnit))
        {
            return (value * _lengthFactors[fromUnit]) / _lengthFactors[toUnit];
        }

        if (_weightFactors.ContainsKey(fromUnit) && _weightFactors.ContainsKey(toUnit))
        {
            return (value * _weightFactors[fromUnit]) / _weightFactors[toUnit];
        }

        throw new ArgumentException("Cannot convert between different unit categories.");
    }
}