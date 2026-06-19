using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Http;
using AutoParking.Core.Enums;

namespace AutoParking.Application.Services
{
    public class AutoParkService : IAutoParkService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IAuthUserService _authUserService;
        private readonly IConfiguration _configuration;
        private readonly IFileStorageService _fileStorageService;
        private readonly IAuditLogService _auditLogService; // EKLENDİ

        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;
        private readonly string vehicleCollection;
        private readonly string pricingSubCollection;
        private readonly string workersSubCollection;
        private readonly string imagesSubCollection;

        public AutoParkService(
            IFirebaseService firebaseService, 
            IConfiguration configuration, 
            IAuthUserService authUserService, 
            IFileStorageService fileStorageService,
            IAuditLogService auditLogService) // CONSTRUCTOR GÜNCELLENDİ
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            _fileStorageService = fileStorageService;
            _authUserService = authUserService;
            _auditLogService = auditLogService;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
            vehicleCollection = _configuration["FbCollectionNames:VehicleCollection"] ?? "";
            pricingSubCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
            workersSubCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
            imagesSubCollection = _configuration["FbCollectionNames:ImagesCollection"] ?? "images";
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<IEnumerable<AutoPark>> GetAllAutoParks()
        {
            return await _firebaseService.GetAllDocuments<AutoPark>(autoparkCollection);
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<AutoPark?> GetAutoParkByIdAsync(string id)
        {
            return await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
        }

        // --- LOGLANACAK (Create) ---
        public async Task<string> CreateAutoParkWithToken(AutoPark autoPark, string token)
        {
            // Token'dan User ID'yi çözüyoruz
            var uid = await _authUserService.GetUidFromToken(token);
            
            autoPark.Info.OwnerId = uid;
            autoPark.Info.CreatedAt = DateTime.UtcNow;
            autoPark.ApiKey = GenerateApiKey();
            var docId = await _firebaseService.AddDocument(autoparkCollection, autoPark);

            // LOGLAMA
            // userId olarak token'dan çözdüğümüz uid'yi kullanıyoruz
            _ = _auditLogService.LogAsync(
                userId: uid,
                action: "CreateAutoPark",
                collection: autoparkCollection,
                docId: docId,
                oldValue: null,
                newValue: autoPark
            );

            return docId;
        }

        // --- LOGLANACAK (Update) ---
        // userId parametresi eklendi
        public async Task UpdateAutoPark(string id, AutoPark autoPark, string userId)
        {
            var existing = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
            if (existing == null)
                throw new KeyNotFoundException($"AutoPark with ID {id} not found");

            // Eski verinin bir kopyasını al (Audit Log için)
            // Sadece kritik bilgileri loglamak istersen anonim obje oluşturabilirsin.
            var oldValue = new { Name = existing.Info.Name, Address = existing.Info.Address, IsActive = existing.Info.IsActive };

            // ID ve CreatedAt korunmalı (Logic gereği)
            // autoPark.Id = id; 
            // autoPark.Info.CreatedAt = existing.Info.CreatedAt;
            // autoPark.Info.UpdatedAt = DateTime.UtcNow;
            
            await _firebaseService.UpdateDocument(autoparkCollection, id, autoPark);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "UpdateAutoPark",
                collection: autoparkCollection,
                docId: id,
                oldValue: oldValue,
                newValue: autoPark
            );
        }

        // --- LOGLANACAK (Delete) ---
        // userId parametresi eklendi
        public async Task<bool> DeleteAutoPark(string id, string userId)
        {
            var existing = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
            if (existing == null)
                throw new KeyNotFoundException($"AutoPark with ID {id} not found");

            await _firebaseService.DeleteDocument(autoparkCollection, id);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteAutoPark",
                collection: autoparkCollection,
                docId: id,
                oldValue: existing, // Silinen veriyi saklıyoruz
                newValue: null
            );

            return true;
        }

        // --- LOGLANMAYACAK (Read Methods) ---
        
        public async Task<IEnumerable<AutoPark>> GetParkingLotsByOwnerIdAsync(string ownerId)
        {
            try
            {
                var result = await _firebaseService.GetDocumentsByField<AutoPark>(
                    autoparkCollection, 
                    "Info.OwnerId", 
                    ownerId
                );
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Kullanıcının otoparkları getirilemedi: {ex.Message}");
            }
        }

        public async Task<IEnumerable<AutoPark>> GetParkingLotsByTokenAsync(string token)
        {
            try
            {
                var uid = await _authUserService.GetUidFromToken(token);
                return await GetParkingLotsByOwnerIdAsync(uid);
            }
            catch (Exception ex)
            {
                throw new Exception($"Token ile otoparklar getirilemedi: {ex.Message}");
            }
        }

        public async Task<IEnumerable<AutoPark>> GetActiveParkingLotsByOwnerIdAsync(string ownerId)
        {
            try
            {
                var conditions = new Dictionary<string, object>
                {
                    { "Info.OwnerId", ownerId },
                    { "Info.IsActive", true }
                };

                return await _firebaseService.GetDocumentsByFields<AutoPark>(autoparkCollection, conditions);
            }
            catch (Exception ex)
            {
                throw new Exception($"Aktif otoparklar getirilemedi: {ex.Message}");
            }
        }

        public async Task<IEnumerable<AutoPark>> GetActiveParkingLotsByTokenAsync(string token)
        {
            var uid = await _authUserService.GetUidFromToken(token);
            return await GetActiveParkingLotsByOwnerIdAsync(uid);
        }

        // public async Task<object> GetCompleteAutoParkWithToken(string id, string token)
        // {
        //     try
        //     {
        //         var uid = await _authUserService.GetUidFromToken(token);
        //         var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
                
        //         if (autoPark?.Info.OwnerId != uid)
        //             throw new UnauthorizedAccessException("Bu otopark size ait değil");

        //         var workers = await _firebaseService.GetSubCollectionDocuments<Worker>(
        //             autoparkCollection, id, workersSubCollection);
                
        //         var parkingSpots = await _firebaseService.GetSubCollectionDocuments<ParkingSpot>(
        //             autoparkCollection, id, parkingSpotsCollection);
                
        //         var pricing = await _firebaseService.GetSubCollectionDocuments<Pricing>(
        //             autoparkCollection, id, pricingSubCollection);
                
        //         var images = await _firebaseService.GetSubCollectionDocuments<ParkingLotImageData>(
        //             autoparkCollection, id, imagesSubCollection);

        //         return new
        //         {
        //             AutoPark = autoPark,
        //             Workers = workers.ToList(),
        //             ParkingSpots = parkingSpots.ToList(),
        //             Pricing = pricing.ToList(),
        //             Images = images.OrderBy(x => x.Order).ToList()
        //         };
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new Exception($"Complete AutoPark getirilemedi: {ex.Message}", ex);
        //     }
        // }

        public async Task<IEnumerable<AutoPark>> GetAutoParksByCity(string city)
        {
            return await _firebaseService.GetDocumentsByField<AutoPark>(
                autoparkCollection, 
                "Info.Address.City", 
                city);
        }

        public async Task<IEnumerable<AutoPark>> GetAutoParksByStatus(bool isActive)
        {
            return await _firebaseService.GetDocumentsByField<AutoPark>(
                autoparkCollection, 
                "Info.IsActive", 
                isActive);
        }
        private static string GenerateApiKey()
        {
            var bytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(bytes)
                .Replace("+", "").Replace("/", "").Replace("=", "");
        }


    }
}