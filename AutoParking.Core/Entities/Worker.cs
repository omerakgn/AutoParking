using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{

    [FirestoreData]
    public class Worker
    {

        [FirestoreDocumentId]
        public string? Id { get; set; }
        [FirestoreDocumentId]
        public required string AutoParkId{ get; set; }

        [FirestoreProperty]
        public required string Name { get; set; }

        [FirestoreProperty]
        public required string Surname { get; set; }

        [FirestoreProperty]
        public required string PhoneNumber { get; set; }

        [FirestoreProperty]
        public FileDocument? IdentityDocument { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
        
        [FirestoreProperty]
        public DateTime? UpdatedAt{ get; set; }




    }


}