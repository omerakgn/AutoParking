using AutoParking.Core.Enums;
using Google.Cloud.Firestore;

namespace AutoParking.Core.Entities
{

    [FirestoreData]
    public class UserDocument
    {
        [FirestoreProperty]
        public DocumentType DocumentType { get; set; }

        [FirestoreProperty]
        public string FileName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string OriginalFileName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string FirebaseStoragePath { get; set; } = string.Empty;

        [FirestoreProperty]
        public string DownloadUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ContentType { get; set; } = string.Empty;

        [FirestoreProperty]
        public long FileSize { get; set; }

       
    }
    
}

