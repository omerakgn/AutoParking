using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{

    [FirestoreData]
    public class AutoParkComment
    {
        [FirestoreDocumentId]
        public string? Id { get; set; }

        [FirestoreProperty]
        public required string Text { get; set; }

        [FirestoreProperty]
        public required int Rating { get; set; }

        [FirestoreProperty]
        public required string UserId { get; set; }

        [FirestoreProperty]
        public string? UserName{ get; set; }

        [FirestoreProperty]
        public DateTime? CreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; }
        
    }

}