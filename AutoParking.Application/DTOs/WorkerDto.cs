using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class WorkerDto
    {
     
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("surname")]
    public string Surname { get; set; }
    
    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber { get; set; }
    }
}