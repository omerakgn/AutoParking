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
        private readonly IAuthenticatedUserService _userRepo;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly string CollectionName;

        public UserService(IFirebaseService firebaseService, IHashService hashService, IFileService fileService, IConfiguration configuration, IAuthenticatedUserService userRepo, IMapper mapper)
        {
            _firebaseService = firebaseService;
            _hashService = hashService;
            _fileService = fileService;
            _configuration = configuration;

            CollectionName = _configuration["FbCollectionNames:BusinessRegistration"] ?? "";

            _userRepo = userRepo;
            _mapper = mapper;
        }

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
                    user.IdentityDocument = await this._fileService.UploadUserDocumentAsync(user.Id, DocumentType.IdentityDocument, request.IdentityDocument);
                }
                if (request.CommercialLicense != null)
                {
                    user.CommercialLicense = await this._fileService.UploadUserDocumentAsync(user.Id, DocumentType.CommercialLicense, request.CommercialLicense);
                }


                var userRecord2 = await _firebaseService.AddDocumentWithDocId(CollectionName, user.Id, user);

                return userRecord2;
            }
            catch (FirebaseAuthException ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"Error creating user: {ex.Message}");
                throw; // Rethrow or handle accordingly
            }
        }

        public async Task<User?> GetUserById(string userId)
        {
            User? user = await _firebaseService.GetDocument<User>(CollectionName, userId);
            return user;
        }

        public async Task<UserDto?> GetUserByEmail(string email)
        {

            var user = await _userRepo.GetUserByEmail(email);
            var userDto = _mapper.Map<UserDto>(user);
            return userDto;

        }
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


        public async Task UpdateUser(string userId, UserDto request)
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
                user.IdentityDocument = await this._fileService.UploadUserDocumentAsync(user.Id, DocumentType.IdentityDocument, request.IdentityDocument);
            }
            if (request.CommercialLicense != null)
            {
                user.CommercialLicense = await this._fileService.UploadUserDocumentAsync(user.Id, DocumentType.CommercialLicense, request.CommercialLicense);
            }
            await _firebaseService.UpdateDocument(CollectionName, userId, user);

        }

        public async Task DeleteUser(string userId)
        {
            await _userRepo.DeleteAsync(userId);
        }

        public async Task<UserDto> GetUserByFirebaseToken(string token)
        {
            var user = await _firebaseService.GetDocumentWithToken<UserDto>(CollectionName, token);
            return user;
        }

        public async Task UpdateAuthenticatedUser(string userId, UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _userRepo.UpdateAsync(userId, user);
        }

       
    }
} 