using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class ParkingSpotDto
    {
    [JsonPropertyName("spotNumber")]
    public string SpotNumber { get; set; }
    
    [JsonPropertyName("isOccupied")]
    public bool IsOccupied { get; set; }
    
    [JsonPropertyName("isCharcingStation")]
    public bool IsCharcingStation { get; set; }
    
    [JsonPropertyName("isDisabledParking")]
    public bool IsDisabledParking { get; set; }
    }
}