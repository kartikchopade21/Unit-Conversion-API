using UnitConverter.Api.Models;

namespace UnitConverter.Api.Services;

public interface IConversionService
{
    ConversionResponse Convert(ConversionRequest request);
}