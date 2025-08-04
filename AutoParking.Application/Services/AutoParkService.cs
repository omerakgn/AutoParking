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
        private readonly string imagesSubCollection;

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
            imagesSubCollection = _configuration["FbCollectionNames:ImagesCollection"] ?? "images";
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

        // AutoParkService.cs - Çoklu fotoğraf desteği eklendi

    public async Task<string> CreateCompleteAutoParkWithToken(
        AutoPark autoPark,
        List<Pricing> pricingList,
        List<Worker> workers,
        List<ParkingSpot> parkingSpots,
        List<IFormFile> workerDocuments,
        List<IFormFile> parkingLotImages, // ✅ DEĞİŞİKLİK: Artık List<IFormFile>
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

             if (parkingLotImages != null && parkingLotImages.Count > 0)
            {
                Console.WriteLine($"Otopark fotoğrafları yükleniyor: {parkingLotImages.Count} adet");
                
                for (int i = 0; i < parkingLotImages.Count; i++)
                {
                    var imageFile = parkingLotImages[i];
                    
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        try
                        {
                            Console.WriteLine($"Fotoğraf {i + 1} yükleniyor: {imageFile.FileName}");
                            
                            var imageDocument = await UploadParkingLotImageAsync(imageFile, autoParkId, i);
                            
                            var imageId = Guid.NewGuid().ToString();
                            var imageData = new ParkingLotImageData
                            {
                                Id = imageId,
                                // ✅ FileDocument base properties
                                DocumentType = "ParkingLotImage",
                                FileName = imageDocument.FileName,
                                OriginalFileName = imageDocument.OriginalFileName,
                                DownloadUrl = imageDocument.DownloadUrl,
                                ContentType = imageDocument.ContentType,
                                FileSize = imageDocument.FileSize,
                                FirebaseStoragePath = imageDocument.FirebaseStoragePath,
                                // ✅ ParkingLotImageData specific properties
                                IsMain = i == 0,
                                Order = i + 1,
                                CreatedAt = DateTime.UtcNow
                            };

                            // ✅ Configuration'dan subcollection adını kullan
                            await _firebaseService.AddDocumentToSubCollectionWithId(
                                autoparkCollection,
                                autoParkId,
                                imagesSubCollection, // Configuration'dan geliyor
                                imageId,
                                imageData);
                            
                            Console.WriteLine($"Fotoğraf {i + 1} başarıyla kaydedildi: {imageDocument.DownloadUrl}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Fotoğraf {i + 1} yükleme hatası: {ex.Message}");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Otopark fotoğrafı yok");
            }

            // 3. Pricing subcollection'ını oluştur (aynı)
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

            // 4. Workers subcollection'ını oluştur (aynı)
            for (int i = 0; i < workers.Count; i++)
            {
                var worker = workers[i];
                worker.Id = Guid.NewGuid().ToString();
                worker.CreatedAt = DateTime.UtcNow;

                // Worker dosyası varsa yükle
                if (i < workerDocuments.Count && workerDocuments[i] != null)
                {
                    var document = workerDocuments[i];
                    var FileDocument = await UploadWorkerDocumentAsync(document, autoParkId, worker.Id);
                    worker.IdentityDocument = FileDocument;
                }

                await _firebaseService.AddDocumentToSubCollectionWithId(
                    autoparkCollection,
                    autoParkId,
                    workersSubCollection,
                    worker.Id,
                    worker);
            }

            // 5. ParkingSpots subcollection'ını oluştur (aynı)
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

    // ✅ YENİ: Çoklu fotoğraf için güncellenmiş upload metodu
    private async Task<FileDocument> UploadParkingLotImageAsync(IFormFile image, string autoParkId, int imageIndex)
    {
        try
        {
            if (image == null || image.Length == 0)
            {
                throw new ArgumentException("Geçersiz dosya");
            }

            // Her fotoğraf için unique dosya adı
            var uniqueFileName = $"{Guid.NewGuid()}_{image.FileName}";
            var storagePath = $"autoparks/{autoParkId}/images/{imageIndex}_{uniqueFileName}";

            Console.WriteLine($"Fotoğraf yükleniyor: {storagePath}");

            await using var stream = image.OpenReadStream();
            var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, image.ContentType);

            Console.WriteLine($"Fotoğraf başarıyla yüklendi: {downloadUrl}");

            var document = new FileDocument
            {
                DocumentType = "ParkingLotImage",
                FileName = uniqueFileName,
                OriginalFileName = image.FileName,
                FirebaseStoragePath = storagePath,
                DownloadUrl = downloadUrl,
                ContentType = image.ContentType,
                FileSize = image.Length,
            };

            return document;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"UploadParkingLotImageAsync hatası: {ex.Message}");
            throw new Exception($"Otopark fotoğrafı yüklenirken hata: {ex.Message}", ex);
        }
    }

        public async Task<FileDocument> UploadWorkerDocumentAsync(IFormFile file, string autoParkId, string workerId)
        {
            try
            {
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var storagePath = $"autoparks/{autoParkId}/workers/{workerId}/{fileName}";

                using var stream = file.OpenReadStream();
                
                // FirebaseStorageService kullanarak dosyayı yükle
                var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, file.ContentType);

                return new FileDocument
                {
                    DocumentType = "IdentityDocument", // Identity document type (enum kullanılıyor)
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