using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class PricingDto
    {

    [JsonPropertyName("spotType")]
    public string SpotType { get; set; }
    
    [JsonPropertyName("pricePerMinute")]
    public double PricePerMinute { get; set; }
    }
}