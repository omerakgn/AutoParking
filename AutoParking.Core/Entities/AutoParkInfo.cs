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
        public double? Longitude { get; set; }

        [FirestoreProperty]
        public double? Latitude { get; set; }

        [FirestoreProperty]
        public int TotalSpots { get; set; }

        [FirestoreProperty]
        public int AvailableSpots { get; set; }

        [FirestoreProperty]
        public int? TotalBicycleSpots{ get; set; }
        
        [FirestoreProperty]
        public int? AvailableBicycleSpots{ get; set; }
        
        [FirestoreProperty]
        public int? TotalMotorcycleSpots{ get; set; }

        [FirestoreProperty]
        public int? AvailableMotorcycleSpots{ get; set; }

        [FirestoreProperty]
        public int? TotalTruckSpots{ get; set; }

        [FirestoreProperty]
        public int? AvailableTruckSpots{ get; set; }

        [FirestoreProperty]
        public int? TotalCarSpots{ get; set; }
        
        [FirestoreProperty]
        public int? AvailableCarSpots{ get; set; }

        [FirestoreProperty]
        public int? TotalElectricCarSpots{ get; set; }

        [FirestoreProperty]
        public int? AvailableElectricCarSpots{ get; set; }

        [FirestoreProperty]
        public int? TotalDisabledCarSpots{ get; set; }

        [FirestoreProperty]
        public int? AvailableDisabledCarSpots{ get; set; }

        [FirestoreProperty]
        public bool IsActive { get; set; }

        [FirestoreProperty]
        public string? OwnerId { get; set; }
 
        [FirestoreProperty] 
        public DateTime CreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime? UpdatedAt{ get; set; }
        
        [FirestoreProperty] 
        public bool HasChargingStation { get; set; }

        [FirestoreProperty] 
        public bool HasBicycleSlot { get; set; }

        [FirestoreProperty] 
        public bool HasCarWash { get; set; }

        [FirestoreProperty] 
        public bool HasSecurity { get; set; }

        [FirestoreProperty] 
        public bool HasDisabledSlot { get; set; }

        [FirestoreProperty] 
        public bool HasMotorcycleSlot { get; set; }

        [FirestoreProperty]
        public bool HasToilet { get; set; }

        [FirestoreProperty]
        public bool HasTruckSlot{ get; set; }

        [FirestoreProperty]
        public bool HasMosque{ get; set; }
        
        [FirestoreProperty] 
        public bool IsFree { get; set; }
        
       
    }




}