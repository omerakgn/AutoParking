using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using AutoMapper;
using AutoParking.Application.DTOs;
using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Services
{
    public class CompleteAutoParkService : ICompleteAutoParkService
    {
        private readonly IAutoParkService _autoParkService;
        private readonly IWorkerService _workerService;
        private readonly IParkSpotService _parkSpotService;
        private readonly IPricingService _pricingService;
        private readonly IMapper _mapper;
        private readonly IFirebaseService _firebaseService;
        private readonly IAuthUserService _authUserService;
        private readonly IFileStorageService _fileStorageService;

        private readonly string autoparkCollection = "parkinglot";
        private readonly string imagesSubCollection = "images";

        public CompleteAutoParkService(
            IAutoParkService autoParkService, 
            IWorkerService workerService,
            IParkSpotService parkSpotService,
            IPricingService pricingService,
            IMapper mapper,
            IFirebaseService firebaseService,
            IAuthUserService authUserService,
            IFileStorageService fileStorageService)
        {
            _autoParkService = autoParkService;
            _workerService = workerService;
            _parkSpotService = parkSpotService;
            _pricingService = pricingService;
            _mapper = mapper;
            _firebaseService = firebaseService;
            _authUserService = authUserService;
            _fileStorageService = fileStorageService;
        }

        #region Main Complete CRUD Operations

        public async Task<string> CreateCompleteAutoParkWithToken(
            
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments,
            List<IFormFile> parkingLotImages,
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

                // 2. Parking lot images'ları yükle
                if (parkingLotImages != null && parkingLotImages.Count > 0)
                {
                    await ProcessParkingLotImagesAsync(autoParkId, parkingLotImages);
                }

                // 3. Pricing subcollection'ını oluştur
                if (pricingList != null && pricingList.Count > 0)
                {
                    await _pricingService.CreateBulkPricing(autoParkId, pricingList);
                }

                // 4. Workers collection'ını oluştur
                if (workers != null && workers.Count > 0)
                {
                    await ProcessWorkersWithDocumentsAsync(autoParkId, workers, workerDocuments);
                }

                // 5. ParkingSpots subcollection'ını oluştur
                if (parkingSpots != null && parkingSpots.Count > 0)
                {
                    await _parkSpotService.CreateBulkParkingSpotsAsync(autoParkId, parkingSpots);
                }

                return autoParkId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Complete AutoPark oluşturulurken hata: {ex.Message}", ex);
            }
        }

        public async Task<string> UpdateCompleteAutoPark(
            string id,
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments,
            List<IFormFile> parkingLotImages,
            List<ExistingImageDto>? existingImages,
            string token)
        {
            try
            {
                var uid = await _authUserService.GetUidFromToken(token);

                var existingAutoPark = await _autoParkService.GetAutoParkByIdAsync(id);
                if (existingAutoPark == null)
                    throw new KeyNotFoundException($"AutoPark with ID {id} not found");

                // CreatedAt'i koru, UpdatedAt'i güncelle
                autoPark.Id = id;
                autoPark.Info.OwnerId = uid;
                autoPark.Info.CreatedAt = existingAutoPark.Info.CreatedAt; // Mevcut CreatedAt'i koru
                autoPark.Info.UpdatedAt = DateTime.UtcNow;
                
                Console.WriteLine("GÜNCELLEME TARİHİ : " + autoPark.Info.UpdatedAt);
                Console.WriteLine("Oluşturulma TARİHİ : " + autoPark.Info.CreatedAt );
                await _firebaseService.UpdateDocument(autoparkCollection, id, autoPark);
                Console.WriteLine("AUTOPARK DOCUMENT UPDATED !!!");
                if (existingImages != null)
                 {
                     // 2. Images güncelle
                     await UpdateParkingLotImagesAsync(id, parkingLotImages, existingImages);
                 }


                // 3. Pricing subcollection'ını güncelle
                if (pricingList != null)
                {

                    await UpdatePricingSubcollectionAsync(id, pricingList);
                    Console.WriteLine("Pricing Updated");
                }

                // 4. Workers collection'ını güncelle
                if (workers != null)
                {
                    await UpdateWorkersAsync(id, workers, workerDocuments);
                    Console.WriteLine("Workers Updated");
                }

                // 5. ParkingSpots subcollection'ını güncelle
                if (parkingSpots != null)
                {
                    await UpdateParkingSpotsSubcollectionAsync(id, parkingSpots);
                    Console.WriteLine("ParkingSpots Updated");
                }

                return id;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Complete AutoPark Güncelleme Hatası");
                throw new Exception($"Complete AutoPark güncelleme hatası: {ex.Message}", ex);
            }
        }

        public async Task DeleteCompleteAutoParkWithToken(string id, string token)
        {
            try
            {
                // Authorization kontrolü
                await ValidateAutoParkOwnership(id, token);
                
                var autopark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, id);

                await _firebaseService.AddDocumentWithDocId(
                    "deleted_parkinglot",
                    id,
                    autopark);
                // 1. Subcollection'ları ve dosyaları sil
                await DeleteAllSubcollectionsAsync(id);
                
                // 2. Ana dökümanı sil
                await _firebaseService.DeleteDocument(autoparkCollection, id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Complete AutoPark silme hatası: {ex.Message}", ex);
            }
        }

        public async Task<object> GetCompleteAsync(string id, HttpRequest request)
        {
            Console.WriteLine("GetCompleteAsync çağrıldı");
            // Token kontrolü
            var authHeader = request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Replace("Bearer ", "");


            // Authorization kontrolü
            await ValidateAutoParkOwnership(id, token);

            Console.WriteLine("Authorization başarılı");

            // Complete AutoPark verilerini getir
            var autoPark = await _autoParkService.GetAutoParkByIdAsync(id);
            Console.WriteLine("AUTOPARK NULL DEĞİL");
            
            var workers = await _workerService.GetAllWorkers(id);
            if(workers == null)
                Console.WriteLine("WORKERS NULL");
            else
                Console.WriteLine("WORKERS NULL DEĞİL");
            var parkingSpots = await _parkSpotService.GetParkingSpotsByAutoParkIdAsync(id);
            var pricing = await _pricingService.GetAllPricingByAutoParkId(id);
            var images = await _firebaseService.GetSubCollectionDocuments<ParkingLotImageData>(
                autoparkCollection, id, imagesSubCollection);

            return new
            {
                AutoPark = autoPark,
                Workers = workers,
                ParkingSpots = parkingSpots,
                Pricing = pricing,
                Images = images.OrderBy(x => x.Order).ToList()
            };
        }

        #endregion

        #region HTTP Request Processing Methods

        public async Task<string> CreateCompleteAsync(HttpRequest request)
        {
            // Token kontrolü
            var authHeader = request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Replace("Bearer ", "");
            
            if (string.IsNullOrEmpty(token))
                throw new UnauthorizedAccessException("Token gerekli");

            // FormData'yı parse et
            var form = await request.ReadFormAsync();
            var parsedData = await ParseRequestAsync(form);

            // Complete AutoPark oluştur
            return await CreateCompleteAutoParkWithToken(
                parsedData.AutoPark,
                parsedData.PricingList,
                parsedData.Workers,
                parsedData.ParkingSpots,
                parsedData.WorkerDocuments,
                parsedData.ParkingLotImages,
                token);
        }

        public async Task<string> UpdateCompleteAsync(string id, HttpRequest request)
        {
            try
            {
                // Token kontrolü
                var authHeader = request.Headers["Authorization"].FirstOrDefault();
                var token = authHeader?.Replace("Bearer ", "");

                if (string.IsNullOrEmpty(token))
                    throw new UnauthorizedAccessException("Token gerekli");

                // FormData'yı parse et
                try
                {
                    var form = await request.ReadFormAsync();
                    var parsedData = await ParseRequestAsync(form, id);
                    return await UpdateCompleteAutoPark(
                    id,
                    parsedData.AutoPark,
                    parsedData.PricingList,
                    parsedData.Workers,
                    parsedData.ParkingSpots,
                    parsedData.WorkerDocuments,
                    parsedData.ParkingLotImages,
                    parsedData.ExistingImages,
                    token);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Parsed data have problem"+ ex.Message);
                }

                return null;
                // Complete AutoPark güncelle
                
            }
            catch(Exception ex)
            {
                Console.WriteLine("UpdateAsync metodunda hata var");
                return null;
            }
            
        }

        public async Task DeleteCompleteAsync(string id, HttpRequest request)
        {
            // Token kontrolü
            var authHeader = request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Replace("Bearer ", "");
            
            if (string.IsNullOrEmpty(token))
                throw new UnauthorizedAccessException("Token gerekli");

            await DeleteCompleteAutoParkWithToken(id, token);
        }

        #endregion

        #region File Upload Methods

        public async Task<FileDocument> UploadParkingLotImageAsync(IFormFile image, string autoParkId, int imageIndex)
        {
            if (image == null || image.Length == 0)
                throw new ArgumentException("Geçersiz dosya");

            var uniqueFileName = $"{Guid.NewGuid()}_{image.FileName}";
            var storagePath = $"autoparks/{autoParkId}/images/{imageIndex}_{uniqueFileName}";

            await using var stream = image.OpenReadStream();
            var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, image.ContentType);

            return new FileDocument
            {
                DocumentType = "ParkingLotImage",
                FileName = uniqueFileName,
                OriginalFileName = image.FileName,
                FirebaseStoragePath = storagePath,
                DownloadUrl = downloadUrl,
                ContentType = image.ContentType,
                FileSize = image.Length,
            };
        }

        public async Task<FileDocument> UploadWorkerDocumentAsync(IFormFile file, string workerId)
        {
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var storagePath = $"workers/{workerId}/{fileName}";

            using var stream = file.OpenReadStream();
            var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, file.ContentType);

            return new FileDocument
            {
                DocumentType = "IdentityDocument",
                FileName = fileName,
                OriginalFileName = file.FileName,
                FirebaseStoragePath = storagePath,
                DownloadUrl = downloadUrl,
                ContentType = file.ContentType,
                FileSize = file.Length
            };
        }

        #endregion

        #region Private Helper Methods

        private async Task ValidateAutoParkOwnership(string autoParkId, string token)
        {
            var uid = await _authUserService.GetUidFromToken(token);
            var autoPark = await _autoParkService.GetAutoParkByIdAsync(autoParkId);
            
            if (autoPark?.Info.OwnerId != uid)
                throw new UnauthorizedAccessException("Bu otopark size ait değil");
        }

        private async Task ProcessParkingLotImagesAsync(string autoParkId, List<IFormFile> parkingLotImages)
        {
            for (int i = 0; i < parkingLotImages.Count; i++)
            {
                var imageFile = parkingLotImages[i];
                
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        var imageDocument = await UploadParkingLotImageAsync(imageFile, autoParkId, i);
                        
                        var imageId = Guid.NewGuid().ToString();
                        var imageData = new ParkingLotImageData
                        {
                            Id = imageId,
                            DocumentType = "ParkingLotImage",
                            FileName = imageDocument.FileName,
                            OriginalFileName = imageDocument.OriginalFileName,
                            DownloadUrl = imageDocument.DownloadUrl,
                            ContentType = imageDocument.ContentType,
                            FileSize = imageDocument.FileSize,
                            FirebaseStoragePath = imageDocument.FirebaseStoragePath,
                            IsMain = i == 0,
                            Order = i + 1,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _firebaseService.AddDocumentToSubCollectionWithId(
                            autoparkCollection,
                            autoParkId,
                            imagesSubCollection,
                            imageId,
                            imageData);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Fotoğraf {i + 1} yükleme hatası: {ex.Message}");
                    }
                }
            }
        }

        private async Task ProcessWorkersWithDocumentsAsync(string autoParkId, List<Worker> workers, List<IFormFile> workerDocuments)
        {
            for (int i = 0; i < workers.Count; i++)
            {

                var worker = workers[i];
                worker.AutoParkId = autoParkId;
                var workerId = Guid.NewGuid().ToString();
                worker.Id = workerId;
                if (i < workerDocuments.Count && workerDocuments[i] != null)
                {
                    var document = workerDocuments[i];


                    var fileDocument = await UploadWorkerDocumentAsync(document, workerId);
                    worker.IdentityDocument = fileDocument;

                    Console.WriteLine("WORKER EMAİL IN COMPLETEAS : " + worker.Email.ToString());
                }

                await _workerService.CreateWorkerWithId(autoParkId, worker, workerId);
                Console.WriteLine("ÇALIŞAN OLUŞIYI");
            }

            
            

        }

        private async Task UpdateParkingLotImagesAsync(string autoParkId, List<IFormFile> newImages, List<ExistingImageDto> existingImages)
        {
            var currentImages = await _firebaseService.GetSubCollectionDocuments<ParkingLotImageData>(
                autoparkCollection, autoParkId, imagesSubCollection);

            var imagesToDelete = currentImages.Where(img => 
                !existingImages.Any(existing => existing.Id == img.Id)).ToList();

            foreach (var imageToDelete in imagesToDelete)
            {
                if (!string.IsNullOrEmpty(imageToDelete.FirebaseStoragePath))
                {
                    await _fileStorageService.DeleteFileAsync(imageToDelete.FirebaseStoragePath);
                }
                
                await _firebaseService.DeleteSubCollectionDocument(
                    autoparkCollection, autoParkId, imagesSubCollection, imageToDelete.Id);
            }

            if (newImages != null && newImages.Count > 0)
            {
                int startOrder = existingImages.Count;
                
                for (int i = 0; i < newImages.Count; i++)
                {
                    var imageFile = newImages[i];
                    
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var imageDocument = await UploadParkingLotImageAsync(imageFile, autoParkId, startOrder + i);
                        
                        var imageId = Guid.NewGuid().ToString();
                        var imageData = new ParkingLotImageData
                        {
                            Id = imageId,
                            DocumentType = "ParkingLotImage",
                            FileName = imageDocument.FileName,
                            OriginalFileName = imageDocument.OriginalFileName,
                            DownloadUrl = imageDocument.DownloadUrl,
                            ContentType = imageDocument.ContentType,
                            FileSize = imageDocument.FileSize,
                            FirebaseStoragePath = imageDocument.FirebaseStoragePath,
                            IsMain = (existingImages.Count == 0 && i == 0),
                            Order = startOrder + i + 1,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _firebaseService.AddDocumentToSubCollectionWithId(
                            autoparkCollection, autoParkId, imagesSubCollection, imageId, imageData);
                    }
                }
            }
        }

        private async Task UpdatePricingSubcollectionAsync(string autoParkId, List<Pricing> pricingList)
        {
            await _pricingService.DeleteAllPricing(autoParkId);
            await _pricingService.CreateBulkPricing(autoParkId, pricingList);
        }

// CompleteAutoParkService.cs

// CompleteAutoParkService.cs

private async Task UpdateWorkersAsync(string autoParkId, List<Worker> workers, List<IFormFile> workerDocuments)
{
    try
    {   
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine("UpdateWorkersAsync BAŞLADI");
        Console.WriteLine($"📥 autoParkId: {autoParkId}");
        Console.WriteLine($"📥 Gelen worker sayısı: {workers?.Count ?? 0}");
        Console.WriteLine($"📥 Gelen dosya sayısı: {workerDocuments?.Count ?? 0}");

        if (workers != null)
        {
            for (int i = 0; i < workers.Count; i++)
            {
                var hasNewFile = workerDocuments != null && 
                                 i < workerDocuments.Count && 
                                 workerDocuments[i] != null;
                
                Console.WriteLine($"\nWorker {i}:");
                Console.WriteLine($"WORKERS : {workers[i].Id}");
                Console.WriteLine($"  ID: '{workers[i].Id}'");
                Console.WriteLine($"  Name: {workers[i].Name}");
                Console.WriteLine($"  Mevcut Belge: {(workers[i].IdentityDocument != null ? "VAR" : "YOK")}");
                Console.WriteLine($"  Yeni Dosya: {(hasNewFile ? workerDocuments[i].FileName : "YOK")}");
            }
        }
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

        var currentWorkers = await _workerService.GetAllWorkers(autoParkId);
        
        if (workers == null || workers.Count == 0)
        {
            foreach (var currentWorker in currentWorkers)
            {
                // ✅ GÜVENLİ SİLME
                if (currentWorker.IdentityDocument?.FirebaseStoragePath != null)
                {
                    try
                    {
                        await _fileStorageService.DeleteFileAsync(currentWorker.IdentityDocument.FirebaseStoragePath);
                        Console.WriteLine($"  🗑️ Belge silindi: {currentWorker.IdentityDocument.FirebaseStoragePath}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  ⚠️ Belge silme hatası (devam ediliyor): {ex.Message}");
                    }
                }
                
                try
                {
                    await _authUserService.DeleteAsync(currentWorker.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ⚠️ Auth silme hatası (devam ediliyor): {ex.Message}");
                }
            }
            
            await _workerService.DeleteAllWorkers(autoParkId);
            Console.WriteLine("✅ Tüm çalışanlar silindi");
            return;
        }

        var incomingWorkerIds = workers
            .Where(w => !string.IsNullOrWhiteSpace(w.Id))
            .Select(w => w.Id.Trim())
            .ToHashSet();
        
        var workersToDelete = currentWorkers.Where(w => !incomingWorkerIds.Contains(w.Id)).ToList();
        
        foreach (var workerToDelete in workersToDelete)
        {
            // ✅ GÜVENLİ SİLME
            if (workerToDelete.IdentityDocument?.FirebaseStoragePath != null)
            {
                try
                {
                    await _fileStorageService.DeleteFileAsync(workerToDelete.IdentityDocument.FirebaseStoragePath);
                    Console.WriteLine($"  🗑️ Belge silindi: {workerToDelete.IdentityDocument.FirebaseStoragePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ⚠️ Belge silme hatası (devam ediliyor): {ex.Message}");
                }
            }
            
            try
            {
                await _authUserService.DeleteAsync(workerToDelete.Id);
                await _workerService.DeleteWorker(workerToDelete.Id);
                Console.WriteLine($"✅ Çalışan silindi: {workerToDelete.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Worker silme hatası: {ex.Message}");
            }
        }

        for (int i = 0; i < workers.Count; i++)
        {
            var worker = workers[i];
            worker.AutoParkId = autoParkId;
            
            bool isNewWorker = string.IsNullOrWhiteSpace(worker.Id);
            bool hasNewFile = workerDocuments != null && 
                              i < workerDocuments.Count && 
                              workerDocuments[i] != null;
            
            Console.WriteLine($"\n📝 Worker {i} İşleniyor:");
            Console.WriteLine($"  - Yeni Worker: {isNewWorker}");
            Console.WriteLine($"  - Yeni Dosya: {hasNewFile}");
            
            if (isNewWorker)
            {
                var workerId = Guid.NewGuid().ToString();
                worker.Id = workerId;
                
                if (hasNewFile)
                {
                    try
                    {
                        var fileDocument = await UploadWorkerDocumentAsync(workerDocuments[i], workerId);
                        worker.IdentityDocument = fileDocument;
                        Console.WriteLine($"  ✅ Yeni belge yüklendi: {workerDocuments[i].FileName}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  ❌ Belge yükleme hatası: {ex.Message}");
                        throw;
                    }
                }
                
                await _workerService.CreateWorkerWithId(autoParkId, worker, workerId);
                Console.WriteLine($"  ✅ Yeni çalışan oluşturuldu: {workerId}");
            }
            else
            {
                var workerId = worker.Id.Trim();
                var existingWorker = currentWorkers.FirstOrDefault(w => w.Id == workerId);
                
                if (existingWorker == null)
                {
                    Console.WriteLine($"  ⚠️ Worker {workerId} bulunamadı, yeni oluşturulacak");
                    await _workerService.CreateWorkerWithId(autoParkId, worker, workerId);
                    continue;
                }
                
                if (hasNewFile)
                {
                    Console.WriteLine($"  🔄 Yeni dosya yükleniyor: {workerDocuments[i].FileName}");
                    
                    // ✅ ESKİ DOSYAYI GÜVENLİ SİL
                    if (existingWorker.IdentityDocument?.FirebaseStoragePath != null)
                    {
                        Console.WriteLine($"  📂 Eski dosya path: '{existingWorker.IdentityDocument.FirebaseStoragePath}'");
                        
                        // ✅ Path geçerli mi kontrol et
                        if (!string.IsNullOrWhiteSpace(existingWorker.IdentityDocument.FirebaseStoragePath))
                        {
                            try
                            {
                                await _fileStorageService.DeleteFileAsync(existingWorker.IdentityDocument.FirebaseStoragePath);
                                Console.WriteLine($"  🗑️ Eski belge silindi");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"  ⚠️ Eski belge silinemedi (devam ediliyor): {ex.Message}");
                                // ✅ Hata olsa da devam et
                            }
                        }
                        else
                        {
                            Console.WriteLine($"  ⚠️ Eski dosya path boş, silme atlanıyor");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"  ℹ️ Mevcut worker'da IdentityDocument yok");
                    }
                    
                    // ✅ YENİ DOSYAYI YÜKLE
                    try
                    {
                        var fileDocument = await UploadWorkerDocumentAsync(workerDocuments[i], workerId);
                        worker.IdentityDocument = fileDocument;
                        Console.WriteLine($"  ✅ Yeni belge yüklendi");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  ❌ Yeni belge yükleme hatası: {ex.Message}");
                        throw;
                    }
                }
                else
                {
                    Console.WriteLine($"  ℹ️ Yeni dosya yok");
                    
                    if (worker.IdentityDocument != null)
                    {
                        Console.WriteLine($"  ✅ Frontend'den mevcut belge bilgisi geldi, korunuyor");
                    }
                    else
                    {
                        Console.WriteLine($"  ℹ️ Mevcut belge korunuyor");
                        worker.IdentityDocument = existingWorker.IdentityDocument;
                    }
                }
                
                await _workerService.UpdateWorker(autoParkId, workerId, worker);
                
                Console.WriteLine($"  ✅ Çalışan güncellendi: {workerId}");
            }
        }
        
        Console.WriteLine("\n✅ UpdateWorkersAsync TAMAMLANDI");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ UpdateWorkersAsync HATASI: {ex.Message}");
        throw new Exception($"Worker güncelleme hatası: {ex.Message}", ex);
    }
}

        private async Task UpdateParkingSpotsSubcollectionAsync(string autoParkId, List<ParkingSpot> parkingSpots)
        {
            await _parkSpotService.DeleteAllParkingSpotsAsync(autoParkId);
            await _parkSpotService.CreateBulkParkingSpotsAsync(autoParkId, parkingSpots);
        }

        private async Task DeleteAllSubcollectionsAsync(string autoParkId)
        {
            try
            {
                var workers = await _workerService.GetAllWorkers(autoParkId);
                foreach (var worker in workers)
                {
                    if (worker.IdentityDocument != null && 
                        !string.IsNullOrEmpty(worker.IdentityDocument.FirebaseStoragePath))
                    {
                        await _fileStorageService.DeleteFileAsync(worker.IdentityDocument.FirebaseStoragePath);
                    }
                }

                var images = await _firebaseService.GetSubCollectionDocuments<ParkingLotImageData>(
                    autoparkCollection, autoParkId, imagesSubCollection);
                foreach (var image in images)
                {
                    if (!string.IsNullOrEmpty(image.FirebaseStoragePath))
                    {
                        await _fileStorageService.DeleteFileAsync(image.FirebaseStoragePath);
                    }
                }
            }
            catch { }

            await _firebaseService.DeleteEntireSubCollection(autoparkCollection, autoParkId, imagesSubCollection);
            await _pricingService.DeleteAllPricing(autoParkId);
            await _workerService.DeleteAllWorkers(autoParkId);
            await _parkSpotService.DeleteAllParkingSpotsAsync(autoParkId);
        }

        private async Task<ParsedRequest> ParseRequestAsync(IFormCollection form, string id = null)
        {
            var result = new ParsedRequest();

            if (!form.ContainsKey("autoPark"))
                throw new ValidationException("autoPark alanı FormData'da bulunamadı.");

            var autoParkJson = form["autoPark"].ToString();
            if (string.IsNullOrEmpty(autoParkJson))
                throw new ValidationException("autoPark verisi boş.");

            AutoParkRequestDto autoParkData;
            try
            {
                autoParkData = JsonSerializer.Deserialize<AutoParkRequestDto>(autoParkJson);
            }
            catch (JsonException ex)
            {
                throw new ValidationException($"AutoPark JSON parse hatası: {ex.Message}");
            }

            if (autoParkData?.Info == null)
                throw new ValidationException("AutoPark Info verisi null.");

            // Images
            result.ParkingLotImages = new List<IFormFile>();
            int imageIndex = 0;
            while (true)
            {
                var imageKey = $"parkingLotImage_{imageIndex}";
                if (form.Files.Any(f => f.Name == imageKey))
                {
                    result.ParkingLotImages.Add(form.Files[imageKey]);
                    imageIndex++;
                }
                else break;
            }

            // Existing images (update için)
            if (!string.IsNullOrEmpty(id))
            {
                var existingImagesJson = form.ContainsKey("existingImages") ? form["existingImages"].ToString() : "[]";
                try
                {
                    result.ExistingImages = JsonSerializer.Deserialize<List<ExistingImageDto>>(existingImagesJson) ?? new List<ExistingImageDto>();
                }
                catch
                {
                    result.ExistingImages = new List<ExistingImageDto>();
                }
            }

            // Pricing, Workers, ParkingSpots
            var pricingJson = form.ContainsKey("pricing") ? form["pricing"].ToString() : "[]";
            var pricingData = JsonSerializer.Deserialize<List<PricingDto>>(pricingJson) ?? new List<PricingDto>();

            var workersJson = form.ContainsKey("workers") ? form["workers"].ToString() : "[]";
            var workersInfo = JsonSerializer.Deserialize<List<WorkerDto>>(workersJson) ?? new List<WorkerDto>();

            result.WorkerDocuments = new List<IFormFile>();
            for (int i = 0; i < workersInfo.Count; i++)
            {
                var fileKey = $"workerDocument_{i}";
                if (form.Files.Any(f => f.Name == fileKey))
                {
                    result.WorkerDocuments.Add(form.Files[fileKey]);
                }
                else
                {
                    result.WorkerDocuments.Add(null);
                }
            }

            var parkingSpotsJson = form.ContainsKey("parkingSpots") ? form["parkingSpots"].ToString() : "[]";
            var parkingSpotsData = JsonSerializer.Deserialize<List<ParkingSpotDto>>(parkingSpotsJson) ?? new List<ParkingSpotDto>();

            // AutoMapper ile dönüştür
            result.AutoPark = _mapper.Map<AutoPark>(autoParkData);
            result.PricingList = _mapper.Map<List<Pricing>>(pricingData);
            result.Workers = _mapper.Map<List<Worker>>(workersInfo);
            result.ParkingSpots = _mapper.Map<List<ParkingSpot>>(parkingSpotsData);
             for (int i = 0; i < workersInfo.Count; i++)
            {
                if (workersInfo[i].IdentityDocument != null)
                {
                    result.Workers[i].IdentityDocument = workersInfo[i].IdentityDocument;
                    Console.WriteLine($"✅ Worker {i} mevcut belgesi korundu: {workersInfo[i].IdentityDocument.FileName}");
                }
                else
                {
                    Console.WriteLine($"ℹ️ Worker {i} için mevcut belge yok");
                }
            }
            return result;
        }

        #endregion

        #region Private Classes

        private class ParsedRequest
        {
            public AutoPark AutoPark { get; set; }
            public List<IFormFile> ParkingLotImages { get; set; } = new List<IFormFile>();
            public List<ExistingImageDto> ExistingImages { get; set; } = new List<ExistingImageDto>();
            public List<Pricing> PricingList { get; set; } = new List<Pricing>();
            public List<Worker> Workers { get; set; } = new List<Worker>();
            public List<IFormFile> WorkerDocuments { get; set; } = new List<IFormFile>();
            public List<ParkingSpot> ParkingSpots { get; set; } = new List<ParkingSpot>();
        }

        #endregion
    }
}