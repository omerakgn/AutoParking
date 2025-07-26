using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class AutoParkInfo
    {
        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;
        
        [FirestoreProperty]
        public string Address { get; set; } = string.Empty;

        [FirestoreProperty]
        public string? City { get; set; }

        [FirestoreProperty]
        public string? District { get; set; }

        [FirestoreProperty]
        public int ParkingFloors{ get; set; }

        [FirestoreProperty]
        public string? Longitude { get; set; }

        [FirestoreProperty]
        public string? Latitude { get; set; }

        [FirestoreProperty]
        public int TotalSpots { get; set; }

        [FirestoreProperty]
        public int AvailableSpots { get; set; }

        [FirestoreProperty]
        public bool IsActive { get; set; }

        [FirestoreProperty]
        public string? OwnerId { get; set; }
        
        [FirestoreProperty] 
        public string? WorkerId { get; set; }
 
        [FirestoreProperty] 
        public DateTime? CreatedAt { get; set; }
        
        [FirestoreProperty] 
        public bool HasChargingStation { get; set; }

        [FirestoreProperty] 
        public bool HasBicycleParking { get; set; }

        [FirestoreProperty] 
        public bool HasCarWash { get; set; }

        [FirestoreProperty] 
        public bool HasSecurity { get; set; }

        [FirestoreProperty] 
        public bool HasDisabledParking { get; set; }

        [FirestoreProperty] 
        public bool HasMotorcycleSlot { get; set; }

        [FirestoreProperty]
        public bool HasToilet { get; set; }

        [FirestoreProperty] 
        public bool IsFree { get; set; }
        
       
    }




}