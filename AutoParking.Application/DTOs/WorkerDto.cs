using System.Text.Json.Serialization;
using AutoParking.Core.Entities;

namespace AutoParking.Application.DTOs
{
    public class WorkerDto
    {

        [JsonPropertyName("id")]
        public string? Id { get; set; }
        
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("surname")]
        public string Surname { get; set; }

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("autoparkId")]
        public string AutoParkId { get; set; }
        
        [JsonPropertyName("identityDocument")]
        public FileDocument? IdentityDocument { get; set; }
    }
}