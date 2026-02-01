using AutoParking.Application.DTOs;
using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces; // IAuditLogService burada
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using AutoParking.Application.Helpers;
using AutoMapper;

namespace AutoParking.Application.Services
{
    public class ParkSpotService : IParkSpotService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly FirestoreDb _firestoreDb;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService; // LOG SERVİSİ EKLENDİ

        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;

        public ParkSpotService(
            FirestoreDb firestoreDb, 
            IConfiguration configuration, 
            IFirebaseService firebaseService, 
            IMapper mapper,
            IAuditLogService auditLogService) // CONSTRUCTOR'A EKLENDİ
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            _mapper = mapper;
            _auditLogService = auditLogService;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
        }
        
        // --- LOGLANACAK (Create) ---
        // userId parametresi eklendi
        public async Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot spot, string userId)
        {
            if (string.IsNullOrEmpty(spot.Id))
                spot.Id = Guid.NewGuid().ToString();

            spot.CreatedAt = DateTime.UtcNow;
            spot.IsOccupied = false;

            var resultId = await _firebaseService.AddDocumentToSubCollectionWithId(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spot.Id, 
                spot);

            // LOGLAMA (Fire & Forget)
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateParkingSpot",
                collection: parkingSpotsCollection,
                docId: spot.Id,
                oldValue: null,
                newValue: spot
            );

            return resultId;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId)
        {
            var spots = await _firebaseService.GetSubCollectionDocuments<ParkingSpot>(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection);

            return spots.ToList();
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<ParkingSpot> GetParkingSpotByIdAsync(string autoParkId, string spotId)
        {
            var spot = await _firebaseService.GetSubCollectionDocument<ParkingSpot>(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotId);

            if (spot == null)
                throw new Exception("Parking spot bulunamadı");

            return spot;
        }

        // --- LOGLANACAK (Delete) ---
        // userId parametresi eklendi
        public async Task<bool> DeleteParkingSpotAsync(string autoParkId, string spotId, string userId)
        {
            // Silmeden önce eski veriyi çekiyoruz ki loga koyabilelim
            var existing = await GetParkingSpotByIdAsync(autoParkId, spotId);
            if (existing == null)
                throw new Exception("Silinecek parking spot bulunamadı");

            await _firebaseService.DeleteSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotId);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteParkingSpot",
                collection: parkingSpotsCollection,
                docId: spotId,
                oldValue: existing, // Silinen veriyi saklıyoruz
                newValue: null
            );

            return true;
        }

        // --- LOGLANACAK (Bulk Create) ---
        // userId parametresi eklendi
        public async Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots, string userId)
        {
            foreach (var spot in parkingSpots)
            {
                if (string.IsNullOrEmpty(spot.Id))
                    spot.Id = Guid.NewGuid().ToString();
                    
                spot.CreatedAt ??= DateTime.UtcNow;
                spot.IsOccupied = false;
            }

            var spotDict = parkingSpots.ToDictionary(s => s.Id, s => s);
            
            await _firebaseService.BatchUpdateSubCollectionDocuments(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotDict);

            // LOGLAMA (Her biri için tek tek log atmak yerine ÖZET log atıyoruz)
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "BulkCreateParkingSpots",
                collection: parkingSpotsCollection,
                docId: autoParkId, // Parent ID veriyoruz
                oldValue: null,
                newValue: new { Count = parkingSpots.Count, FirstItemId = parkingSpots.FirstOrDefault()?.Id }
            );
        }

        // --- LOGLANACAK (Delete All) ---
        // userId parametresi eklendi
        public async Task<bool> DeleteAllParkingSpotsAsync(string autoParkId, string userId)
        {
            await _firebaseService.DeleteSubCollectionRecursive(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteAllParkingSpots",
                collection: parkingSpotsCollection,
                docId: autoParkId,
                oldValue: null,
                newValue: new { Status = "All Deleted" }
            );

            return true;
        }

        public async Task<string> CreateRentalAsync(string autoParkId, string parkSpotId, RentalTime rental, string userId)
        {
            var collectionPath = $"{autoparkCollection}/{autoParkId}/{parkingSpotsCollection}/{parkSpotId}/rental_time";
        
            rental.CreatedAt = DateTime.UtcNow;
            
            // YENİ: Status default olarak Active atanıyor
            rental.status = "active"; 
            rental.OccupiedBy = userId;
            
            var rentalId = await _firebaseService.CreateDocumentAsync(collectionPath, rental);
            
            Console.WriteLine($"Rental oluşturuldu - ID: {rentalId}, ParkSpot: {parkSpotId}, Status: active");

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateRental",
                collection: "rental_time",
                docId: rentalId,
                oldValue: null,
                newValue: rental // Status: Active olarak loglanacak
            );
            
            return rentalId;
        }

        // --- GÜNCELLENDİ (Toggle Status) ---
        public async Task<bool> ToggleParkingSpotStatusAsync(string autoParkId, string spotId, bool isActive, string userId)
        {
            var existing = await GetParkingSpotByIdAsync(autoParkId, spotId);
            if (existing == null)
                throw new Exception("Güncellenecek parking spot bulunamadı");

            var oldState = new { IsActive = existing.IsActive, IsOccupied = existing.IsOccupied };
            var isOccupied = existing.IsOccupied;
            
            existing.IsActive = isActive;

            if (isOccupied == true)
            {
                // Buradaki mantık aynı kalıyor: Kiralama varsa iptal et (Cancel/Soft Delete)
                await DeleteCurrentRental(autoParkId, spotId, userId);
                existing.IsActive = false; 
            }
            
            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotId, 
                existing);

            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "ToggleParkingSpotStatus",
                collection: parkingSpotsCollection,
                docId: spotId,
                oldValue: oldState,
                newValue: new { IsActive = existing.IsActive }
            );

            return true;
        }
        public async Task DeleteCurrentRental(string autoParkId, string parkSpotId, string userId)
        {
            var now = Timestamp.FromDateTime(DateTime.UtcNow);
            
            // 1. TAM YOLU OLUŞTUR (Path Construction)
            // Örn: "parkinglot/123/parkingspots/456/rental_time"
            var fullPath = $"{autoparkCollection}/{autoParkId}/{parkingSpotsCollection}/{parkSpotId}/rental_time";
            
            // 2. MEVCUT METODUNU KULLAN (GetAllDocuments path kabul eder)
            var allRentals = await _firebaseService.GetAllDocuments<RentalTime>(fullPath);

            // 3. Aktif olan kiralamayı bul
            var activeRental = allRentals.FirstOrDefault(r => 
                r.status == "active" && 
                (Timestamp.FromDateTime(r.StartTime) <= now && 
                Timestamp.FromDateTime(r.EndTime) >= now));

            if (activeRental != null)
            {
                var oldStatus = activeRental.status;

                // 4. Durumu güncelle
                activeRental.status = "cancelled";
                
                // 5. MEVCUT METODUNU KULLAN (UpdateDocument path kabul eder)
                // collectionName parametresine fullPath veriyoruz.
                await _firebaseService.UpdateDocument(fullPath, activeRental.Id, activeRental);

                Console.WriteLine($"Rental İPTAL EDİLDİ (Soft Delete) - ID: {activeRental.Id}");

                // 6. LOGLAMA
                _ = _auditLogService.LogAsync(
                    userId: userId,
                    action: "CancelActiveRental",
                    collection: "rental_time",
                    docId: activeRental.Id,
                    oldValue: new { Status = oldStatus },
                    newValue: new { Status = "cancelled" }
                );
            }
            else
            {
                Console.WriteLine($"İptal edilecek aktif kiralama bulunamadı - ParkSpot: {parkSpotId}");
            }
        }


    }
}