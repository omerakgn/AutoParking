using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class AutoParkEarnings
    {
        [FirestoreProperty]
        public double TotalEarnings { get; set; }

        [FirestoreProperty]
        public double TotalCashEarnings { get; set; }

        [FirestoreProperty]
        public double TotalCardEarnings { get; set; }

        [FirestoreProperty]
        public double TotalOnlineEarnings { get; set; }
    }
}