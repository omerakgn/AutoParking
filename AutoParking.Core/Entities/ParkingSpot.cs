using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class ParkingSpot
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public required string SpotNumber { get; set; }

        [FirestoreProperty]
        public required bool IsOccupied { get; set; }

        [FirestoreProperty]
        public string? VehicleId { get; set; }

        [FirestoreProperty]
        public DateTime? OccupiedSince { get; set; }
        
        [FirestoreProperty]
        public string? OccupiedBy{ get; set; }

        [FirestoreProperty]
        public DateTime? FreedAt { get; set; }

        [FirestoreProperty]
        public DateTime? CreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime? UpdateAt{ get; set; }

        [FirestoreProperty]
        public bool IsCharcingStation{ get; set; }

        [FirestoreProperty]
        public bool IsDisabledParking{ get; set; }

        [FirestoreProperty]
        public int Floor { get; set; }
        
     


  

    }
} 