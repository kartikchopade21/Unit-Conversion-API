namespace UnitConverter.Api.Services.Strategies;

public interface IConversionStrategy
{
    bool CanConvert(string fromUnit, string toUnit);
    double Convert(double value, string fromUnit, string toUnit);
}