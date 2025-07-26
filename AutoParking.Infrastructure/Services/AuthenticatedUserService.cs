using AutoParking.Application.DTOs;
using AutoParking.Core;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Infrastructure.Services
{
    public class AuthenticatedUserService : IAuthenticatedUserService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string CollectionName;
        private readonly string ProjectId;

        public AuthenticatedUserService(FirestoreDb firestoreDb, IConfiguration configuration)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            CollectionName = _configuration["FbCollectionNames:BusinessRegistration"] ?? "";
            ProjectId = _configuration["Firebase:ProjectId"];
        }


        public async Task<User?> GetByIdAsync(string userId)
        {
            var userRecord = await FirebaseAuth.DefaultInstance.GetUserAsync(userId);

            return new User
            {
                Id = userRecord.Uid,
                Email = userRecord.Email,
                Name = userRecord.DisplayName,
                Surname = "",
                BusinessName = "",
                PhoneNumber = userRecord.PhoneNumber,

            };
        }


        public async Task UpdateAsync(string userId, User user)
        {
            UserRecord existingUserRecord = await FirebaseAuth.DefaultInstance.GetUserAsync(userId);


            var userRecordArgs = new UserRecordArgs()
            {
                Uid = userId,
                Password = user.Password,
                Email = user.Email,
                DisplayName = user.Name,
                PhoneNumber = user.PhoneNumber
            };

            await FirebaseAuth.DefaultInstance.UpdateUserAsync(userRecordArgs);

        }

        public async Task DeleteAsync(string userId)
        {
            await FirebaseAuth.DefaultInstance.DeleteUserAsync(userId);

        }

        public async Task<User> GetUserByEmail(string email)
        {
            UserRecord userRecord = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(email);

            if (userRecord == null) return null!;

            return new User
            {
                Id = userRecord.Uid,
                Email = userRecord.Email ?? "",
                PhoneNumber = userRecord.PhoneNumber ?? "",
                Name = userRecord.DisplayName ?? "",
                Surname = "",
                BusinessName = "",
            };

        }

        public async Task<DocumentSnapshot?> CheckFirebaseUserExists(string email) //YENİ BİR USERREPOSİTORY YAPINCA BUNU ORADA YAP !!!
        {
            try
            {
                // Firestore veritabanı referansı
                FirestoreDb db = FirestoreDb.Create(ProjectId);


                Query query = db.Collection(CollectionName).WhereEqualTo("Email", email);
                QuerySnapshot querySnapshot = await query.GetSnapshotAsync();

                // Eşleşen kullanıcı varsa ilk dokümanı döndür
                if (querySnapshot.Documents.Count > 0)
                {
                    return querySnapshot.Documents[0];
                }

                return null;
            }
            catch (Exception ex)
            {
                // Hata durumunda exception'ı tekrar fırlat
                throw new Exception("Email kontrol edilemedi." + ex.Message);
            }

        }
        public async Task<string> GetUidFromToken(string token)
        {
            try
            {
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
                return decodedToken.Uid ?? throw new Exception("UID not found in token");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting UID from token: {ex.Message}");
            }
        }
    }
}
