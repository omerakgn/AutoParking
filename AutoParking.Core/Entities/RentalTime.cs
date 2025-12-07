using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class RentalTime
    {
        [FirestoreDocumentId]
        public int Id { get; set; }

        [FirestoreProperty]
        public DateTime StartTime { get; set; }

        [FirestoreProperty]
        public DateTime EndTime { get; set; }
        
        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
        
        [FirestoreProperty]
        public ParkingSpotType SpotType { get; set; }
        
        [FirestoreProperty]
        public string? OccupiedBy { get; set; } = "System";
        
        [FirestoreProperty]
        public string VehicleId { get; set; }

    }
}