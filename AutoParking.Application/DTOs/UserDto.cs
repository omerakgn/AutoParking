
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.DTOs
{
    public class UserDto
    {
        public string? Id{ get; set; }
        public string? Name { get; set; }
        public  string? Surname { get; set; }
        public  string? Email { get; set; }
        public  string? Password { get; set; }
        public  string? BusinessName { get; set; }
        public  string? PhoneNumber { get; set; }

        [JsonIgnore] public IFormFile? IdentityDocument { get; set; }
        [JsonIgnore] public IFormFile? CommercialLicense { get; set; }
       
    }
}
