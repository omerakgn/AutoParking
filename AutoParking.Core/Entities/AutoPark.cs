using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class AutoPark
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public string? ApiKey { get; set; }
        
        [FirestoreProperty]
        public required AutoParkInfo Info { get; set; }

        [FirestoreProperty]
        public AutoParkEarnings? Earnings { get; set; } = new();

        public List<ParkingLotImageData> Images { get; set; } = new();

        public List<Pricing> Pricing { get; set; } = new();

        public List<ParkingSpot> ParkingSpots { get; set; } = new();
        public List<AutoParkComment> Comments { get; set; } = new();
        public List<Worker> Workers { get; set; } = new();
        

        
    }
} 