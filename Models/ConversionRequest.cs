using System.ComponentModel.DataAnnotations;

namespace UnitConverter.Api.Models;

public class ConversionRequest
{
    [Required]
    public double Value { get; set; }

    [Required]
    public string FromUnit { get; set; } = string.Empty;

    [Required]
    public string ToUnit { get; set; } = string.Empty;
}