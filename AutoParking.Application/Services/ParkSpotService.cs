using AutoParking.Application.DTOs;
using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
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
        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;

        public ParkSpotService(FirestoreDb firestoreDb, IConfiguration configuration,IFirebaseService firebaseService,IMapper mapper)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            _mapper = mapper;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
        }
        
             
        public async Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot spot)
        {
            if (string.IsNullOrEmpty(spot.Id))
                spot.Id = Guid.NewGuid().ToString();

            spot.CreatedAt = DateTime.UtcNow;
            spot.IsOccupied = false;

            return await _firebaseService.AddDocumentToSubCollectionWithId(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spot.Id, 
                spot);
        }
        public async Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId)
        {
            var spots = await _firebaseService.GetSubCollectionDocuments<ParkingSpot>(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection);

            return spots.ToList();
        }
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
        

        public async Task<bool> DeleteParkingSpotAsync(string autoParkId, string spotId)
        {
            var existing = await GetParkingSpotByIdAsync(autoParkId, spotId);
            if (existing == null)
                throw new Exception("Silinecek parking spot bulunamadı");

            await _firebaseService.DeleteSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotId);

            return true;
        }

        public async Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots)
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
        }

        public async Task<bool> DeleteAllParkingSpotsAsync(string autoParkId)
        {
            

            await _firebaseService.DeleteSubCollectionRecursive(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection);
            return true;
        }

        // FOR WORKER 


        public async Task<bool> ToggleParkingSpotStatusAsync(string autoParkId, string spotId, bool isActive)
        {
            var existing = await GetParkingSpotByIdAsync(autoParkId, spotId);
            if (existing == null)
                throw new Exception("Güncellenecek parking spot bulunamadı");
            var isOccupied = existing.IsOccupied;
            existing.IsActive = isActive;
            if (isOccupied == true)
            {
                await DeleteCurrentRental(autoParkId, spotId);

                existing.IsActive = false;
            }
            existing.IsActive = isActive;

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection, 
                spotId, 
                existing);

            return true;
        }
        

        public async Task DeleteCurrentRental(string autoParkId, string parkSpotId)
        {
            
            var now = Timestamp.FromDateTime(DateTime.UtcNow);
            var collectionPath = $"parkinglot/{autoParkId}/parkingspots/{parkSpotId}/rental_time";

            await _firebaseService.DeleteSubCollectionWithConditionAsync(collectionPath, document =>
            {
                var data = document.ToDictionary();

                if (data.ContainsKey("StartTime") && data.ContainsKey("EndTime"))
                {
                    var startDate = (Timestamp)data["StartTime"];
                    var endDate = (Timestamp)data["EndTime"];

                    // Şu anki zaman kiralama aralığı içindeyse true döner (silinecek)
                    bool isActive = now >= startDate && now <= endDate;
                    Console.WriteLine(
                        $"Kiralama kontrol ediliyor - ParkSpot: {parkSpotId}, " +
                        $"Başlangıç: {startDate.ToDateTime():yyyy-MM-dd HH:mm}, " +
                        $"Bitiş: {endDate.ToDateTime():yyyy-MM-dd HH:mm}, " +
                        $"Şu An: {now.ToDateTime():yyyy-MM-dd HH:mm}, " +
                        $"Aktif mi: {isActive}");
                    if (isActive)
                    {
                        Console.WriteLine(
                            $"Aktif kiralama siliniyor - ParkSpot: {parkSpotId}, " +
                            $"Başlangıç: {startDate.ToDateTime():yyyy-MM-dd HH:mm}, " +
                            $"Bitiş: {endDate.ToDateTime():yyyy-MM-dd HH:mm}");
                    }

                    return isActive;
                }

                return false;
            });

            Console.WriteLine($"ParkSpot {parkSpotId} için aktif kiralamalar silindi.");
            
        }

        public async Task<string> CreateRentalAsync(string autoParkId, string parkSpotId, RentalTime rental)
        {
           var collectionPath = $"parkinglot/{autoParkId}/parkingspots/{parkSpotId}/rental_time";
        
            // CreatedAt otomatik set et
            rental.CreatedAt = DateTime.UtcNow;
            
            var rentalId = await _firebaseService.CreateDocumentAsync(collectionPath, rental);
            
            Console.WriteLine($"Rental oluşturuldu - ID: {rentalId}, ParkSpot: {parkSpotId}");
            
            return rentalId;
        }
    }




}