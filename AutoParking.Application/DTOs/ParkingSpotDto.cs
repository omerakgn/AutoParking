using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class ParkingSpotDto
    {
        [JsonPropertyName("spotNumber")]
        public string SpotNumber { get; set; }

        [JsonPropertyName("floor")]
        public int Floor { get; set; }

        [JsonPropertyName("spotType")]
        public string SpotType { get; set; }

        [JsonPropertyName("isActive")]
        
        public bool IsActive{ get; set; }

    }
}