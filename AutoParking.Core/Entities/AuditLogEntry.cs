using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class AuditLogEntry
    {
        [FirestoreProperty]
        public string Action { get; set; }      // Örn: "UpdatePrice"

        [FirestoreProperty]
        public string Collection { get; set; }  // Örn: "parkings"

        [FirestoreProperty]
        public string DocumentId { get; set; }  // Örn: "park_123"

        [FirestoreProperty]
        public string UserId { get; set; }      // Örn: "user_abc"

        [FirestoreProperty]
        public object? OldValue { get; set; }   // Eski veri (Opsiyonel)

        [FirestoreProperty]
        public object? NewValue { get; set; }   // Yeni veri

        [FirestoreProperty]
        public Timestamp CreatedAt { get; set; } // İşlem zamanı
    }
}