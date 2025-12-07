using AutoParking.Core.Common;
using AutoParking.Core.Enums;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class User : IUserProfile
    {
        [FirestoreDocumentId]
        public string? Id { get; set; } = default!;

        [FirestoreProperty]
        public required string Name { get; set; }

        [FirestoreProperty]
        public required string Surname { get; set; }

        [FirestoreProperty]
        public required string BusinessName { get; set; }


        [FirestoreProperty]
        public required string PhoneNumber { get; set; }

        [FirestoreProperty]
        public required string Email { get; set; }

        [FirestoreProperty]
        public DateTime? CreatedAt { get; set; }

        [FirestoreProperty]
        public Boolean? IsConfirmed { get; set; }

        [FirestoreProperty]
        public FileDocument? IdentityDocument { get; set; }

        [FirestoreProperty]
        public FileDocument? CommercialLicense { get; set; }


        [FirestoreProperty]
        public string Status { get; set; } 

        [FirestoreProperty]
        public DateTime? ApprovedAt { get; set; }

        [FirestoreProperty]
        public string? RejectionReason { get; set; }

        [FirestoreProperty]
        public string? CheckedBy { get; set; }
        
        [FirestoreProperty]
        public DateTime? UpdatedAt{ get; set; }
        public string? Password { get; set; }
        
        
    }
} 