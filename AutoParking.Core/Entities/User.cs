using AutoParking.Core.Enums;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{
    [FirestoreData]
    public class User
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
        public UserDocument? IdentityDocument { get; set; }

        [FirestoreProperty]
        public UserDocument? CommercialLicense { get; set; }


        [FirestoreProperty]
        public ApprovalStatus Status { get; set; } = ApprovalStatus.UnderReview;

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