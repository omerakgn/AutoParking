using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class Pricing
    {

        [FirestoreProperty]
        public string? Id { get; set; }
        
        [FirestoreProperty]
        public string FromHour { get; set; }

        [FirestoreProperty]
        public string ToHour { get; set; }

        [FirestoreProperty]
        public double Price { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        
    }
} 