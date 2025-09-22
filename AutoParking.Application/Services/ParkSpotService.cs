using AutoParking.Application.DTOs;
using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using AutoParking.Application.Helpers;
namespace AutoParking.Application.Services
{

    public class ParkSpotService : IParkSpotService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly FirestoreDb _firestoreDb;
        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;

        public ParkSpotService(FirestoreDb firestoreDb, IConfiguration configuration,IFirebaseService firebaseService)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;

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
            await _firebaseService.DeleteEntireSubCollection(
                autoparkCollection, 
                autoParkId, 
                parkingSpotsCollection);
            return true;
        }

        // FOR WORKER 
        
       public async Task<bool> UpdateParkingSpotAsync(string autoParkId, string spotId, ParkingSpotEditByWorkerDto spot)
        {
            var existing = await GetParkingSpotByIdAsync(autoParkId, spotId);
            if (existing == null)
                throw new Exception("Güncellenecek parking spot bulunamadı");

            spot.Id = spotId;
            var updates = DtoHelper.ToDictionary(spot);

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection,
                autoParkId,
                parkingSpotsCollection,
                spotId,
                spot);

            return true;
        }

    



    }




}