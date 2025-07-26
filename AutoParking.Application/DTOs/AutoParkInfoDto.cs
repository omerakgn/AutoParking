using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
  public class AutoParkInfoDto
    {
      [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("address")]
    public string Address { get; set; }
    
    [JsonPropertyName("latitude")]
    public string Latitude { get; set; }
    
    [JsonPropertyName("longitude")]
    public string Longitude { get; set; }
    
    [JsonPropertyName("totalSpots")]
    public int TotalSpots { get; set; }
    
    [JsonPropertyName("availableSpots")]
    public int AvailableSpots { get; set; }
    
    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }
    
    [JsonPropertyName("hasChargingStation")]
    public bool HasChargingStation { get; set; }
    
    [JsonPropertyName("hasBicycleParking")]
    public bool HasBicycleParking { get; set; }
    
    [JsonPropertyName("hasCarWash")]
    public bool HasCarWash { get; set; }
    
    [JsonPropertyName("hasSecurity")]
    public bool HasSecurity { get; set; }
    
    [JsonPropertyName("hasDisabledParking")]
    public bool HasDisabledParking { get; set; }
    
    [JsonPropertyName("hasMotorcycleSlot")]
    public bool HasMotorcycleSlot { get; set; }
    
    [JsonPropertyName("hasToilet")]
    public bool HasToilet { get; set; }
    
    [JsonPropertyName("isFree")]
    public bool IsFree { get; set; }
    }
    
}