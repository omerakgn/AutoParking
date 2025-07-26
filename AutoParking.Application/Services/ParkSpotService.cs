using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{

    public class ParkSpotService : IParkSpotService
    {
        
        private readonly IConfiguration _configuration;
        private readonly FirestoreDb _firestoreDb;
        private readonly string autoparkCollection;
        private readonly string parkingSpotsCollection;

        public ParkSpotService(FirestoreDb firestoreDb, IConfiguration configuration)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            parkingSpotsCollection = _configuration["FbCollectionNames:ParkingSpotCollection"] ?? "";
        }
        
             
        public async Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot spot)
        {
           
            try
            {
                if (string.IsNullOrEmpty(spot.Id))
                    spot.Id = Guid.NewGuid().ToString();

                spot.CreatedAt = DateTime.UtcNow;

                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(parkingSpotsCollection)
                    .Document(spot.Id);

                await docRef.SetAsync(spot);

                return spot.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Alt koleksiyon olarak ParkingSpot eklenemedi: {ex.Message}");
            }
        }

        public async Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId)
        {
            
            try
            {
                var snapshot = await _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(parkingSpotsCollection)
                    .GetSnapshotAsync();

                return snapshot.Documents.Select(d => d.ConvertTo<ParkingSpot>()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Alt koleksiyondan ParkingSpot alınamadı: {ex.Message}");
            }
        }
        
        public async Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots)
        {
            try
            {
                WriteBatch batch = _firestoreDb.StartBatch();

                foreach (var spot in parkingSpots)
                {
                    spot.CreatedAt ??= DateTime.UtcNow;
                    spot.IsOccupied = false;

                    var spotRef = _firestoreDb.Collection(autoparkCollection).Document(autoParkId)
                                .Collection(autoparkCollection).Document();

                    batch.Set(spotRef, spot);
                }

                await batch.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Toplu ParkingSpot eklenirken hata: {ex.Message}");
            }
        }

    



    }




}