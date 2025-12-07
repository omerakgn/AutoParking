using AutoParking.Core.Common;
using AutoParking.Core.Entities;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Interfaces
{
    public interface IAuthUserService
    {
        Task<User?> GetByIdAsync(string userId);
        Task CreateAuthAsync(string userId, IUserProfile user, string role);
        Task UpdateAsync(string userId, IUserProfile user);
        Task DeleteAsync(string userId);
        Task<User> GetUserByEmail(string email);
        Task<DocumentSnapshot?> CheckFirebaseUserExists(string email);
        Task<string> GetUidFromToken(string token);
        
    }
}
