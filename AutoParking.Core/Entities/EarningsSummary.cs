using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class EarningsSummary
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public string AutoParkId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string PeriodType { get; set; } = string.Empty; // "daily" | "monthly"

        [FirestoreProperty]
        public string PeriodKey { get; set; } = string.Empty;  // "2026-01-20" | "2026-01"

        [FirestoreProperty]
        public double TotalEarnings { get; set; }

        [FirestoreProperty]
        public double TotalCashEarnings { get; set; }

        [FirestoreProperty]
        public double TotalCardEarnings { get; set; }

        [FirestoreProperty]
        public double TotalOnlineEarnings { get; set; }

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; }
    }
}