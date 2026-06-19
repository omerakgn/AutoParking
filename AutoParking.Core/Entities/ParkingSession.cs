using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class ParkingSession
    {
        // Kimlik & Durum
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public string PlateNumber { get; set; } = string.Empty;

        [FirestoreProperty]
        public string AutoParkId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string SpotType { get; set; } = "Standard";

        [FirestoreProperty]
        public string Status { get; set; } = "active";

        // Giriş
        [FirestoreProperty]
        public DateTime EntryTime { get; set; }

        [FirestoreProperty]
        public string EntryMethod { get; set; } = string.Empty;

        [FirestoreProperty]
        public string? EntryWorkerId { get; set; }

        // Çıkış & Ücret
        [FirestoreProperty]
        public DateTime? ExitTime { get; set; }

        [FirestoreProperty]
        public string? ExitMethod { get; set; }

        [FirestoreProperty]
        public string? ExitWorkerId { get; set; }

        [FirestoreProperty]
        public int? DurationMinutes { get; set; }

        [FirestoreProperty]
        public double? PricePerMinute { get; set; }

        [FirestoreProperty]
        public double? TotalFee { get; set; }

        // Ödeme
        [FirestoreProperty]
        public string? PaymentMethod { get; set; }

        [FirestoreProperty]
        public string? PaidByType { get; set; }

        [FirestoreProperty]
        public string? PaidById { get; set; }

        [FirestoreProperty]
        public DateTime? PaymentTime { get; set; }

        // Denetim
        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; }
    }
}