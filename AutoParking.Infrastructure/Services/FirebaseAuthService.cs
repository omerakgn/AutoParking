using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoParking.Core.Entities;
using BCrypt.Net;
using AutoParking.Application.DTOs;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using System.Text.Json;
using AutoParking.Core.Interfaces;

namespace AutoParking.Infrastructure.Services
{
   public class FirebaseAuthService : IAuthService
    {
        private readonly FirestoreDb _db;
        private readonly IConfiguration _config;

        public FirebaseAuthService(FirestoreDb db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }
            
        public async Task<AuthResult?> AuthenticateAsync(string email, string password)
        {
            UserRecord userRecord;
            try
            {
                userRecord = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(email);
            }
            catch (FirebaseAuthException ex)
            {
                return new AuthResult { Success = false };
            }
            
            // 2. İlk giriş kontrolünü YAP (henüz LastSignInTimestamp güncellenmeden)
            bool isFirstLogin = userRecord.UserMetaData.LastSignInTimestamp == null;
            
            // 3. Debug için logla
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Creation Time: {userRecord.UserMetaData.CreationTimestamp}");
            Console.WriteLine($"Last Sign In BEFORE auth: {userRecord.UserMetaData.LastSignInTimestamp}");
            Console.WriteLine($"Is First Login: {isFirstLogin}");
            
            // 4. ŞİMDİ şifre kontrolü yap
            bool isPasswordValid = await VerifyPasswordAsync(email, password);
            if (!isPasswordValid)
            {
                return new AuthResult { Success = false };
            }
            
            var uid = userRecord.Uid;
            
            // 5. Custom token oluştur
            var additionalClaims = new Dictionary<string, object>();
    
            if (isFirstLogin)
            {
                additionalClaims["token_type"] = "temporary";
                additionalClaims["allowed_actions"] = new[] { "change-password", "logout" };
                additionalClaims["expires_at"] = DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds();
            }
            else
            {
                additionalClaims["token_type"] = "access";
                additionalClaims["full_access"] = true;
            }
            
            string customToken = await FirebaseAuth.DefaultInstance.CreateCustomTokenAsync(uid, additionalClaims);

            return new AuthResult
            {
                Success = true,
                Token = customToken,
                IsFirstLogin = isFirstLogin,
                TokenType = isFirstLogin ? "temporary" : "access",
                Claims = additionalClaims
            };
                
        }

        public async Task<bool> VerifyPasswordAsync(string email, string password)
        {

            var httpClient = new HttpClient();
            var payload = new
            {
                email,
                password,
                returnSecureToken = true
            };
            
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");
            var _apiKey = _config["Firebase:ApiKey"];
            var response = await httpClient.PostAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_apiKey}",
                content);
            
            if (!response.IsSuccessStatusCode)
            {
                // Password verification failed
                return false;
            }
            
            return true;
   
    }
    
    }


}