using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.DTOs
{
    public class AutoParkRequestDto
    {
        [JsonPropertyName("info")]
        public AutoParkInfoDto Info { get; set; }
        
      
    }
}