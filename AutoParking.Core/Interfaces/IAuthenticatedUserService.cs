using AutoParking.Core.Entities;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Interfaces
{
    public interface IAuthenticatedUserService
    {
        Task<User?> GetByIdAsync(string userId);
        Task UpdateAsync(string userId, User user);
        Task DeleteAsync(string userId);
        Task<User> GetUserByEmail(string email);
        Task<DocumentSnapshot?> CheckFirebaseUserExists(string email);
        Task<string> GetUidFromToken(string token);
        
    }
}
