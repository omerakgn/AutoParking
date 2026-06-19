using Google.Cloud.Firestore;

namespace AutoParking.Core.Interfaces
{
    public interface IFirebaseService
    {
        Task<string> AddDocument<T>(string collectionName, T data);
        Task<string> AddDocumentWithDocId<T>(string collectionName, string docRefId, T data);
        Task<T?> GetDocument<T>(string collectionName, string documentId);
        Task<IEnumerable<T>> GetAllDocuments<T>(string collectionName);
        Task<string> CreateDocumentAsync<T>(string collectionPath, T data) where T : class; 
        Task UpdateDocument<T>(string collectionName, string documentId, T data);
        Task DeleteDocument(string collectionName, string documentId);
        Task<T?> GetDocumentWithToken<T>(string collectionName, string token);
        Task<IEnumerable<T>> GetDocumentsByField<T>(string collectionName, string fieldPath, object value);
        Task<IEnumerable<T>> GetDocumentsByFields<T>(string collectionName, Dictionary<string, object> conditions);
        Task<IEnumerable<T>> GetDocumentsWithCustomQuery<T>(string collectionName, Func<CollectionReference, Query> queryBuilder);
        Task<IEnumerable<T>> GetSubCollectionDocuments<T>(string collectionName, string docId, string subCollectionName);
        Task<string> AddDocumentToSubCollectionWithId<T>(string collectionName, string docId, string subCollectionName, string subDocId, T data);
        Task<string> AddDocumentToSubCollection<T>(string collectionName, string docId, string subCollectionName, T data);
        Task UpdateSubCollectionDocument<T>(string collectionName, string docId, string subCollectionName, string subDocId, T data);
        Task DeleteSubCollectionDocument(string collectionName, string docId, string subCollectionName, string subDocId);
        Task<T?> GetSubCollectionDocument<T>(string collectionName, string docId, string subCollectionName, string subDocId);
        Task<IEnumerable<T>> GetSubCollectionDocumentsByField<T>(string collectionName, string docId, string subCollectionName, string fieldPath, object value);
        Task DeleteEntireSubCollection(string collectionName, string docId, string subCollectionName);
        Task BatchUpdateCollectionDocuments<T>(string collectionName, Dictionary<string, T> documentsToUpdate);
        Task BatchUpdateSubCollectionDocuments<T>(string collectionName, string docId, string subCollectionName, Dictionary<string, T> documentsToUpdate);
        Task BatchDeleteSubCollectionDocuments(string collectionName, string docId, string subCollectionName, List<string> documentIds);
        Task<int> DeleteDocumentsByField<T>(string collectionName, string fieldName, T fieldValue);
        Task DeleteSubCollectionWithConditionAsync(string fullPath, Func<DocumentSnapshot, bool> condition);

        Task DeleteSubCollectionRecursive(string collectionName, string docId, string subCollectionName);
        Task IncrementFields(string collectionName, string documentId, Dictionary<string, double> increments);

        // Girişte: otopark dolu değilse AvailableSpots'u 1 azaltır (true), doluysa dokunmaz (false)
        Task<bool> TryDecrementAvailableSpotsAsync(string collectionName, string docId);

        // Çıkışta: AvailableSpots'u 1 artırır, TotalSpots'u aşmaz
        Task IncrementAvailableSpotsAsync(string collectionName, string docId);
        Task IncrementOrCreateFields(string collectionName, string documentId, Dictionary<string, object> baseFields, Dictionary<string, double> increments);
    }
} 