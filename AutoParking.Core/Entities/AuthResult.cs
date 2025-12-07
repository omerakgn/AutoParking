namespace AutoParking.Core.Entities
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public bool IsFirstLogin { get; set; }
        public string TokenType { get; set; } // "access" veya "temporary"
        public Dictionary<string, object> Claims { get; set; } = new();
        public string Role { get; set; }
    }
}