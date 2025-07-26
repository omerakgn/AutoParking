using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class Vehicle
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = default!;

        [FirestoreProperty]
        public required string LicensePlate { get; set; }

        [FirestoreProperty]
        public required string Brand { get; set; }

        [FirestoreProperty]
        public required string Model { get; set; }

        [FirestoreProperty]
        public DateTime? EntryTime { get; set; }

        [FirestoreProperty]
        public DateTime? ExitTime { get; set; }

        [FirestoreProperty]
        public string? ParkingSpotId { get; set; }

        [FirestoreProperty]
        public DateTime? CreatedAt { get; set; }
    }
} 