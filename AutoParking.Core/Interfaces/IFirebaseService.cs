using Google.Cloud.Firestore;

namespace AutoParking.Core.Interfaces
{
    public interface IFirebaseService
    {
        Task<string> AddDocument<T>(string collectionName, T data);
        Task<string> AddDocumentWithDocId<T>(string collectionName, string docRefId, T data);
        Task<T?> GetDocument<T>(string collectionName, string documentId);
        Task<IEnumerable<T>> GetAllDocuments<T>(string collectionName);
        Task UpdateDocument<T>(string collectionName, string documentId, T data);
        Task DeleteDocument(string collectionName, string documentId);
        Task<T?> GetDocumentWithToken<T>(string collectionName, string token);
        Task<IEnumerable<T>> GetDocumentsByField<T>(string collectionName, string fieldPath, object value);
        Task<IEnumerable<T>> GetDocumentsByFields<T>(string collectionName, Dictionary<string, object> conditions);
        Task<IEnumerable<T>> GetDocumentsWithCustomQuery<T>(string collectionName, Func<CollectionReference, Query> queryBuilder);
        Task<IEnumerable<T>> GetSubCollectionDocuments<T>(string collectionName, string docId, string subCollectionName);
        Task<string> AddDocumentToSubCollectionWithId<T>(string collectionName, string docId, string subCollectionName, string subDocId, T data);
        Task<string> AddDocumentToSubCollection<T>(string collectionName, string docId, string subCollectionName, T data);
    }
} 