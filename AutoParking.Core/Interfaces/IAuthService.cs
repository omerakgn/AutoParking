using AutoParking.Core.Entities;

namespace AutoParking.Core.Interfaces
{
    
    public interface IAuthService
    {
        Task<AuthResult?> AuthenticateAsync(string email, string password);
        Task<bool> VerifyPasswordAsync(string email, string password);
    }


}