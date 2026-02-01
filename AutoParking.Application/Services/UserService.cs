using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using FirebaseAdmin.Auth;
using AutoParking.Core.Enums;
using Microsoft.Extensions.Configuration;
using AutoParking.Core;
using AutoMapper;
using Google.Cloud.Firestore;

namespace AutoParking.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IHashService _hashService;
        private readonly IFileService _fileService;
        private readonly IAuthUserService _userRepo;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService; // EKLENDİ
        
        private readonly string CollectionName;

        public UserService(
            IFirebaseService firebaseService, 
            IHashService hashService, 
            IFileService fileService, 
            IConfiguration configuration, 
            IAuthUserService userRepo, 
            IMapper mapper,
            IAuditLogService auditLogService) // GÜNCELLENDİ
        {
            _firebaseService = firebaseService;
            _hashService = hashService;
            _fileService = fileService;
            _configuration = configuration;
            _userRepo = userRepo;
            _mapper = mapper;
            _auditLogService = auditLogService;

            CollectionName = _configuration["FbCollectionNames:BusinessRegistration"] ?? "";
        }

        // CreateUser genelde Public bir işlem olduğu için userId parametresi almaz.
        // Log için "Oluşturulan ID" kullanılır.
        public async Task<string> CreateUser(UserDto request)
        {
            try
            {
                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = request.Name,
                    Surname = request.Surname,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    BusinessName = request.BusinessName,
                    CreatedAt = DateTime.UtcNow,
                    IsConfirmed = null,
                };

                if (request.IdentityDocument != null)
                {
                    user.IdentityDocument = await this._fileService.UploadFileDocumentAsync(user.Id, "IdentityDocument", request.IdentityDocument);
                }
                if (request.CommercialLicense != null)
                {
                    user.CommercialLicense = await this._fileService.UploadFileDocumentAsync(user.Id, "CommercialLicense", request.CommercialLicense);
                }

                var userRecord2 = await _firebaseService.AddDocumentWithDocId(CollectionName, user.Id, user);

                // LOGLAMA
                // Create işleminde Actor (Yapan) = Yeni Kullanıcının Kendisi
                _ = _auditLogService.LogAsync(
                    userId: user.Id, 
                    action: "RegisterUser",
                    collection: CollectionName,
                    docId: user.Id,
                    oldValue: null,
                    newValue: user
                );

                return userRecord2;
            }
            catch (FirebaseAuthException ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                throw;
            }
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<User?> GetUserById(string userId)
        {
            User? user = await _firebaseService.GetDocument<User>(CollectionName, userId);
            return user;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<UserDto?> GetUserByEmail(string email)
        {
            var user = await _userRepo.GetUserByEmail(email);
            var userDto = _mapper.Map<UserDto>(user);
            return userDto;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<DocumentSnapshot?> CheckFirebaseUserExist(string email)
        {
            var existingUser = await _userRepo.CheckFirebaseUserExists(email);
            if (existingUser != null)
            {
                Console.WriteLine("Aynı kullanıcı var");
                return existingUser;
            }
            return null;
        }

        // --- LOGLANACAK (Update) ---
        // request yapan "actorUserId" eklendi. Genelde userId ile aynıdır ama admin de yapıyor olabilir.
        public async Task UpdateUser(string userId, UserDto request, string actorUserId)
        {
            // Basitleştirme: Bu metotta User objesi sıfırdan oluşturuluyor gibi duruyor.
            // Mevcut veriyi alıp üzerine yazmak daha doğru olabilir ama kod yapını bozmadım.
            
            var user = new User
            {
                Id = Guid.NewGuid().ToString(), // DİKKAT: Burada yeni ID oluşturuyorsun, Update işleminde ID değişmez normalde. Logic hatası olabilir.
                // Mevcut koda sadık kalıyorum ama burayı kontrol etmeni öneririm. 
                // Eğer userId parametresi varsa Id = userId olmalı.
                // Kodunu bozmamak için senin mantığınla devam ediyorum ama ID'ye dikkat.
                Name = request.Name,
                Surname = request.Surname,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                BusinessName = request.BusinessName,
                CreatedAt = DateTime.UtcNow,
                IsConfirmed = null,
            };
            
            // Eğer update ise ID sabit kalmalı:
             user.Id = userId; // Bunu ekledim çünkü update işleminde ID değişirse yeni kayıt olur.

            if (request.IdentityDocument != null)
            {
                user.IdentityDocument = await this._fileService.UploadFileDocumentAsync(user.Id,  "IdentityDocument", request.IdentityDocument);
            }
            if (request.CommercialLicense != null)
            {
                user.CommercialLicense = await this._fileService.UploadFileDocumentAsync(user.Id, "CommercialLicense", request.CommercialLicense);
            }
            
            await _firebaseService.UpdateDocument(CollectionName, userId, user);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: actorUserId,
                action: "UpdateUser",
                collection: CollectionName,
                docId: userId,
                oldValue: null, // Eski veriyi çekmedik
                newValue: user
            );
        }

        // --- LOGLANACAK (Delete) ---
        public async Task DeleteUser(string userId, string actorUserId)
        {
            await _userRepo.DeleteAsync(userId);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: actorUserId,
                action: "DeleteUser",
                collection: CollectionName,
                docId: userId,
                oldValue: null,
                newValue: null
            );
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<UserDto> GetUserByFirebaseToken(string token)
        {
            var user = await _firebaseService.GetDocumentWithToken<UserDto>(CollectionName, token);
            return user;
        }

        // --- LOGLANACAK (Password Change / Auth Update) ---
        public async Task UpdateAuthenticatedUser(string userId, UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _userRepo.UpdateAsync(userId, user);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId, // Kendisi değiştiriyor
                action: "ChangePassword/UpdateAuth",
                collection: CollectionName,
                docId: userId,
                oldValue: null,
                newValue: "Password/Auth Updated"
            );
        }
    }
}