using AutoParking.Application.DTOs;
using AutoParking.Core;
using AutoParking.Core.Common;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Google.Rpc;
using Microsoft.Extensions.Configuration;
using AutoParking.Application.Interfaces;
namespace AutoParking.Infrastructure.Services
{
    public class AuthUserService : IAuthUserService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly FirebaseAuth _firebaseAuth;
        private readonly IEmailService _emailService;

        private readonly string CollectionName;
        private readonly string ProjectId;

        public AuthUserService(FirestoreDb firestoreDb, IConfiguration configuration, IEmailService emailService)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseAuth = FirebaseAuth.DefaultInstance;
            _emailService = emailService;
            
            CollectionName = _configuration["FbCollectionNames:BusinessRegistration"] ?? "";
            ProjectId = _configuration["Firebase:ProjectId"];

        }


        public async Task<User?> GetByIdAsync(string userId)
        {
            var userRecord = await _firebaseAuth.GetUserAsync(userId);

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

        public async Task CreateAuthAsync(string userId, IUserProfile user, string role)
        {
            try
            {
                Console.WriteLine("CREATE AUTH METODUNA GİRDİ !!!" + user.Id);

                Console.WriteLine("existing user bloğunu geçti");
                var userRecordArgs = new UserRecordArgs()
                {
                    Uid = user.Id,
                    Email = user.Email,
                    DisplayName = user.Name,
                    Password = PasswordGenerator.GeneratePassword(),
                    EmailVerified = true,
                    Disabled = false
                };

                if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
                {
                    string formattedPhone = FormatPhoneNumberToE164(user.PhoneNumber);

                    Console.WriteLine($"   Phone (E.164): '{formattedPhone}'");

                    if (!string.IsNullOrEmpty(formattedPhone))
                    {
                        userRecordArgs.PhoneNumber = formattedPhone;
                    }
                }
                
                Console.WriteLine("USER RECORD OLUŞTURULDU");
                try{
                    var createdUser = await FirebaseAuth.DefaultInstance.CreateUserAsync(userRecordArgs);
                    Console.WriteLine("USER CREATED : " + createdUser);

                    await FirebaseAuth.DefaultInstance.SetCustomUserClaimsAsync(createdUser.Uid, new Dictionary<string, object>()
                    {
                        { "role", role }
                    });
                Console.WriteLine("CLAIMS ATANDI !!!");
                }catch(Exception ex)
                {
                    Console.WriteLine("USER OLUŞTURULAMADI HATA : " + ex.Message);
                    throw new Exception("USER OLUŞTURULAMADI HATA : " + ex.Message);
                }
                
                

                try
                {
                    await _emailService.SendWelcomeEmailAsync(
                        user.Email, 
                        user.Name, 
                        user.Email, 
                        userRecordArgs.Password!
                    );
                    
                    Console.WriteLine($"✅ Hoş geldin email'i gönderildi: {user.Email}");
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"⚠️ Email gönderilemedi (devam ediliyor): {emailEx.Message}");
                    // Email hatası olsa da devam et
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Kullanıcı oluştururken hata var  : " + ex.Message);
            }


        }

        public async Task UpdateAsync(string userId, IUserProfile user)
        {
            UserRecord existingUserRecord = await _firebaseAuth.GetUserAsync(userId);

            var userRecordArgs = new UserRecordArgs()
            {
                Uid = userId,
                Email = user.Email,
                DisplayName = $"{user.Name} {user.Surname}",
            };

            // ✅ ŞİFRE KONTROLÜ - BOŞ DEĞİLSE GÜNCELLE
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                userRecordArgs.Password = user.Password;
                Console.WriteLine("   🔑 Şifre güncellenecek");
            }
            else
            {
                Console.WriteLine("   ℹ️ Şifre korunuyor (güncelleme yok)");
            }

            if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                string formattedPhone = FormatPhoneNumberToE164(user.PhoneNumber);
                
                Console.WriteLine($"   Phone (E.164): '{formattedPhone}'");
                
                if (!string.IsNullOrEmpty(formattedPhone))
                {
                    userRecordArgs.PhoneNumber = formattedPhone;
                }
                else
                {
                    Console.WriteLine("   ⚠️ Telefon numarası formatlanamadı, atlanıyor");
                }
            }


            var updatedUser = await _firebaseAuth.UpdateUserAsync(userRecordArgs);


        }

        public async Task DeleteAsync(string userId)
        {
            await _firebaseAuth.DeleteUserAsync(userId);

        }

        public async Task<User> GetUserByEmail(string email)
        {
            UserRecord userRecord = await _firebaseAuth.GetUserByEmailAsync(email);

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
                var decodedToken = await _firebaseAuth.VerifyIdTokenAsync(token);
                return decodedToken.Uid ?? throw new Exception("UID not found in token");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting UID from token: {ex.Message}");
            }
        }

        private string FormatPhoneNumberToE164(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            // Boşluk, tire, parantez temizle
            string cleaned = new string(phoneNumber.Where(char.IsDigit).ToArray());

            Console.WriteLine($"   📞 Temizlenmiş numara: '{cleaned}'");

            // Türkiye için format kontrolü
            if (cleaned.StartsWith("0"))
            {
                // 05xxxxxxxxx -> +905xxxxxxxxx
                cleaned = cleaned.Substring(1);
                return $"+90{cleaned}";
            }
            else if (cleaned.StartsWith("90"))
            {
                // 905xxxxxxxxx -> +905xxxxxxxxx
                return $"+{cleaned}";
            }
            else if (cleaned.StartsWith("5") && cleaned.Length == 10)
            {
                // 5xxxxxxxxx -> +905xxxxxxxxx
                return $"+90{cleaned}";
            }
            else if (phoneNumber.StartsWith("+"))
            {
                // Zaten E.164 formatında
                return phoneNumber;
            }
            else
            {
                // Diğer durumlar için +90 ekle
                return $"+90{cleaned}";
            }
        }

    }
}