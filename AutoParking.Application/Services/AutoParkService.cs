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
        private readonly IAuthenticatedUserService _authUserService;
        private readonly IConfiguration _configuration;
        private readonly IFileStorageService _fileStorageService;
        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;
        private readonly string vehicleCollection;
        private readonly string pricingSubCollection;
        private readonly string workersSubCollection;


        public AutoParkService(IFirebaseService firebaseService, IConfiguration configuration, IAuthenticatedUserService authUserService, IFileStorageService fileStorageService)
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            _fileStorageService = fileStorageService;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
            vehicleCollection = _configuration["FbCollectionNames:VehicleCollection"] ?? "";
            _authUserService = authUserService;

            pricingSubCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
            workersSubCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
            _fileStorageService = fileStorageService;
        }

         public async Task<IEnumerable<AutoPark>> GetAllAutoParks()
        {
            return await _firebaseService.GetAllDocuments<AutoPark>(autoparkCollection);
        }

        public async Task<AutoPark?> GetAutoPark(string id)
        {
            return await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
        }

        public async Task<string> CreateAutoParkWithToken(AutoPark autoPark, string token)
        {
            autoPark.Info.CreatedAt = DateTime.UtcNow;
            var uid = await _authUserService.GetUidFromToken(token);
            
            autoPark.Info.OwnerId = uid;
            autoPark.Info.CreatedAt = DateTime.UtcNow;
            return await _firebaseService.AddDocument(autoparkCollection, autoPark);
        }

        public async Task UpdateAutoPark(string id, AutoPark autoPark)
        {
            var existing = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);
            if (existing == null)
                throw new KeyNotFoundException($"AutoPark with ID {id} not found");

            autoPark.Id = id;
            autoPark.Info.CreatedAt = existing.Info.CreatedAt;
            await _firebaseService.UpdateDocument(autoparkCollection, id, autoPark);
        }
        
        public async Task<IEnumerable<AutoPark>> GetParkingLotsByOwnerIdAsync(string ownerId)
        {
            try
            {
                Console.WriteLine($"Aranan OwnerId: {ownerId}");
                
                var result = await _firebaseService.GetDocumentsByField<AutoPark>(
                    autoparkCollection, 
                    "Info.OwnerId", 
                    ownerId
                );
                
                Console.WriteLine($"Firebase'den dönen sonuç sayısı: {result.Count()}");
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
                Console.WriteLine($"Token'dan elde edilen UID: {uid}");
                
                var result = await GetParkingLotsByOwnerIdAsync(uid);
                Console.WriteLine($"Bulunan otopark sayısı: {result.Count()}");
                
                return result;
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

        // YENİ METOD: Complete AutoPark oluşturma
        public async Task<string> CreateCompleteAutoParkWithToken(
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments,
            string token)
        {
            try
            {
                // Token'dan UID al
                var uid = await _authUserService.GetUidFromToken(token);
                
                // 1. Ana AutoPark dökümanını oluştur
                autoPark.Id = Guid.NewGuid().ToString();
                autoPark.Info.OwnerId = uid;
                autoPark.Info.CreatedAt = DateTime.UtcNow;

                var autoParkId = await _firebaseService.AddDocumentWithDocId(
                    autoparkCollection, 
                    autoPark.Id, 
                    autoPark);

                // 2. Pricing subcollection'ını oluştur
                foreach (var pricing in pricingList)
                {
                    pricing.Id = Guid.NewGuid().ToString();
                    pricing.CreatedAt = DateTime.UtcNow;

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        pricingSubCollection,
                        pricing.Id,
                        pricing);
                }

                // 3. Workers subcollection'ını oluştur (dosya yükleme ile)
                for (int i = 0; i < workers.Count; i++)
                {
                    var worker = workers[i];
                    worker.Id = Guid.NewGuid().ToString();
                    worker.CreatedAt = DateTime.UtcNow;

                    // Worker dosyası varsa yükle
                    if (i < workerDocuments.Count && workerDocuments[i] != null)
                    {
                        var document = workerDocuments[i];
                        var userDocument = await UploadWorkerDocumentAsync(document, autoParkId, worker.Id);
                        worker.IdentityDocument = userDocument;
                    }

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        workersSubCollection,
                        worker.Id,
                        worker);
                }

                // 4. ParkingSpots subcollection'ını oluştur
                foreach (var spot in parkingSpots)
                {
                    spot.Id = Guid.NewGuid().ToString();
                    spot.CreatedAt = DateTime.UtcNow;
                    spot.IsOccupied = false; // Varsayılan olarak boş

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        parkingSpotsCollection,
                        spot.Id,
                        spot);
                }

                return autoParkId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Complete AutoPark oluşturulurken hata: {ex.Message}", ex);
            }
        }

        // Alternatif: Token olmadan (test için)
        public async Task<string> CreateCompleteAutoPark(
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments)
        {
            try
            {
                // 1. Ana AutoPark dökümanını oluştur
                autoPark.Id = Guid.NewGuid().ToString();
                autoPark.Info.CreatedAt = DateTime.UtcNow;

                var autoParkId = await _firebaseService.AddDocumentWithDocId(
                    autoparkCollection, 
                    autoPark.Id, 
                    autoPark);

                // 2. Pricing subcollection'ını oluştur
                foreach (var pricing in pricingList)
                {
                    pricing.Id = Guid.NewGuid().ToString();
                    pricing.CreatedAt = DateTime.UtcNow;

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        pricingSubCollection,
                        pricing.Id,
                        pricing);
                }

                // 3. Workers subcollection'ını oluştur
                for (int i = 0; i < workers.Count; i++)
                {
                    var worker = workers[i];
                    worker.Id = Guid.NewGuid().ToString();
                    worker.CreatedAt = DateTime.UtcNow;

                    if (i < workerDocuments.Count && workerDocuments[i] != null)
                    {
                        var document = workerDocuments[i];
                        var fileInfo = await UploadWorkerDocumentAsync(document, autoParkId, worker.Id);
                        worker.IdentityDocument = fileInfo;
                    }

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        workersSubCollection,
                        worker.Id,
                        worker);
                }

                // 4. ParkingSpots subcollection'ını oluştur
                foreach (var spot in parkingSpots)
                {
                    spot.Id = Guid.NewGuid().ToString();
                    spot.CreatedAt = DateTime.UtcNow;
                    spot.IsOccupied = false;

                    await _firebaseService.AddDocumentToSubCollectionWithId(
                        autoparkCollection,
                        autoParkId,
                        parkingSpotsCollection,
                        spot.Id,
                        spot);
                }

                return autoParkId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Complete AutoPark oluşturulurken hata: {ex.Message}", ex);
            }
        }

        public async Task<UserDocument> UploadWorkerDocumentAsync(IFormFile file, string autoParkId, string workerId)
        {
            try
            {
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var storagePath = $"autoparks/{autoParkId}/workers/{workerId}/{fileName}";

                using var stream = file.OpenReadStream();
                
                // FirebaseStorageService kullanarak dosyayı yükle
                var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, file.ContentType);

                return new UserDocument
                {
                    DocumentType = DocumentType.IdentityDocument, // Identity document type (enum kullanılıyor)
                    FileName = fileName,
                    OriginalFileName = file.FileName,
                    FirebaseStoragePath = storagePath,
                    DownloadUrl = downloadUrl,
                    ContentType = file.ContentType,
                    FileSize = file.Length
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Worker dökümanı yüklenirken hata: {ex.Message}", ex);
            }
        }

    }
} 