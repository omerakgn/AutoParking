using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class PricingDto
    {
    [JsonPropertyName("fromHour")]
    public string FromHour { get; set; }
    
    [JsonPropertyName("toHour")]
    public string ToHour { get; set; }
    
    [JsonPropertyName("price")]
    public double Price { get; set; }
    }
}