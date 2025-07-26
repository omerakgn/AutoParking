using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class AutoParkRequestDto
    {   
        [JsonPropertyName("info")] 
        public AutoParkInfoDto Info { get; set; }
    }
}