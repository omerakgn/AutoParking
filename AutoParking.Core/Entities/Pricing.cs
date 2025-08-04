using Google.Cloud.Firestore;
using AutoParking.Core.Enums;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class Pricing
    {

        [FirestoreProperty]
        public string? Id { get; set; }
        
        [FirestoreProperty]
        public string SpotType{get;set;}

        [FirestoreProperty]
        public double PricePerMinute { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        
    }
} 