using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class ParkingLotImageData : FileDocument
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public bool IsMain { get; set; } = false;

        [FirestoreProperty]
        public int Order { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
    }


}
