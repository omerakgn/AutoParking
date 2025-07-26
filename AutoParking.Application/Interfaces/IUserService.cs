using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;

namespace AutoParking.Application.Interfaces
{
    public interface IUserService
    {
        Task<string> CreateUser(UserDto user);
        Task<User?> GetUserById(string userId);
        Task<UserDto?> GetUserByEmail(string email);
        Task<DocumentSnapshot?> CheckFirebaseUserExist(string email);
        Task UpdateUser(string userId, UserDto user);
        Task DeleteUser(string userId);
        Task<UserDto> GetUserByFirebaseToken(string token);
        Task UpdateAuthenticatedUser(string userId, UserDto user);

        
    }
} 