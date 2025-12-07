using AutoParking.Core.Common;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{

    [FirestoreData]
    public class Worker : IUserProfile
    {

        [FirestoreDocumentId]
        
        public string? Id { get; set; }

        [FirestoreProperty]
        public required string AutoParkId { get; set; }

        [FirestoreProperty]
        public required string Name { get; set; }

        [FirestoreProperty]
        public required string Surname { get; set; }

        [FirestoreProperty]
        public required string PhoneNumber { get; set; }

        [FirestoreProperty]
        public required string Email { get; set; }

        [FirestoreProperty]
        public FileDocument? IdentityDocument { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; }

        public string? Password { get; set; }



    }


}