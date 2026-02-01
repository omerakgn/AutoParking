using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class RentalTime
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public DateTime StartTime { get; set; }

        [FirestoreProperty]
        public DateTime EndTime { get; set; }
        
        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
        
        public ParkingSpotType SpotType { get; set; }

        [FirestoreProperty("SpotType")] 
        public string SpotTypeString
        {
            get 
            { 
                // Kaydederken: Enum -> String (Örn: "Standard")
                return SpotType.ToString(); 
            }
            set 
            {
                // Okurken: String -> Enum (Örn: "Standard" -> SpotType.Standard)
                if (Enum.TryParse<ParkingSpotType>(value, true, out var parsedEnum))
                {
                    SpotType = parsedEnum;
                }
                else
                {
                    // Eğer veritabanındaki yazı Enum'da yoksa varsayılan bir değer ata
                    SpotType = ParkingSpotType.Standard; 
                }
            }
        }
        
        [FirestoreProperty]
        public string? OccupiedBy { get; set; } = "System";
        
        [FirestoreProperty]
        public string VehicleId { get; set; }

        [FirestoreProperty]
        public string? status {get; set; }

    }
}