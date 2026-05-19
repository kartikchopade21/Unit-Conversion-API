using System;
using System.Collections.Generic;
using UnitConverter.Api.Models;
using UnitConverter.Api.Services.Strategies;

namespace UnitConverter.Api.Services;

public class ConversionService : IConversionService
{
    private readonly IEnumerable<IConversionStrategy> _strategies;

    public ConversionService(IEnumerable<IConversionStrategy> strategies)
    {
        _strategies = strategies;
    }

    public ConversionResponse Convert(ConversionRequest request)
    {
        foreach (var strategy in _strategies)
        {
            if (strategy.CanConvert(request.FromUnit, request.ToUnit))
            {
                var resultValue = strategy.Convert(request.Value, request.FromUnit, request.ToUnit);
                
                return new ConversionResponse
                {
                    OriginalValue = request.Value,
                    ConvertedValue = Math.Round(resultValue, 4), // Optional: round for clean API output
                    FromUnit = request.FromUnit,
                    ToUnit = request.ToUnit
                };
            }
        }

        throw new ArgumentException($"Conversion from '{request.FromUnit}' to '{request.ToUnit}' is not supported or units belong to different categories.");
    }
}