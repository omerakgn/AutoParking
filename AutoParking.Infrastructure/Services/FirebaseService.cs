using Google.Cloud.Firestore;
using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using FirebaseAdmin.Auth;

namespace AutoParking.Infrastructure.Services
{
    public class FirebaseService : IFirebaseService
    {
        private readonly FirestoreDb _db;

        public FirebaseService(FirestoreDb db)
        {
            _db = db;
        }

        public async Task<string> AddDocumentWithDocId<T>(string collectionName, string docRefId, T data)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(docRefId);



                await docRef.SetAsync(data);
                return docRef.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding document: {ex.Message}");
            }
        }

        public async Task<string> AddDocument<T>(string collectionName, T data)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document();



                await docRef.SetAsync(data);
                return docRef.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding document: {ex.Message}");
            }
        }

        public async Task<T?> GetDocument<T>(string collectionName, string documentId)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(documentId);
                var snapshot = await docRef.GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<T>() : default;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting document: {ex.Message}");
            }
        }

        public async Task UpdateDocument<T>(string collectionName, string documentId, T data)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(documentId);
                await docRef.SetAsync(data, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating document: {ex.Message}");
            }
        }

        public async Task DeleteDocument(string collectionName, string documentId)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(documentId);
                await docRef.DeleteAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting document: {ex.Message}");
            }
        }

        public async Task<IEnumerable<T>> GetAllDocuments<T>(string collectionName)
        {
            try
            {
                var collection = _db.Collection(collectionName);
                var snapshot = await collection.GetSnapshotAsync();

                var documents = new List<T>();
                foreach (var doc in snapshot.Documents)
                {
                    var item = doc.ConvertTo<T>();
                    if (item is User user)
                    {
                        user.Id = doc.Id;
                    }
                    documents.Add(item);
                }

                return documents;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all documents: {ex.Message}");
            }
        }


        public async Task<T?> GetDocumentWithToken<T>(string collectionName, string token)
        {

            try
            {
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
                var uid = decodedToken.Uid;
                if (uid == null)
                {
                    throw new Exception($"Token not verified");
                }
                var docRef = _db.Collection(collectionName).Document(uid);
                var snapshot = await docRef.GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<T>() : default;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting document: {ex.Message}");
            }


        }
        public async Task<IEnumerable<T>> GetDocumentsByField<T>(string collectionName, string fieldPath, object value)
        {
            try
            {
                var collection = _db.Collection(collectionName);
                var query = collection.WhereEqualTo(fieldPath, value);
                var snapshot = await query.GetSnapshotAsync();

                var documents = new List<T>();
                foreach (var doc in snapshot.Documents)
                {
                    if (doc.Exists)
                    {
                        var item = doc.ConvertTo<T>();
                        documents.Add(item);
                    }
                }

                return documents;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting documents by field: {ex.Message}");
            }
        }

        // Multiple field'lar ile sorgulama
        public async Task<IEnumerable<T>> GetDocumentsByFields<T>(string collectionName, Dictionary<string, object> conditions)
        {
            try
            {
                var collection = _db.Collection(collectionName);
                Query query = collection;

                foreach (var condition in conditions)
                {
                    query = query.WhereEqualTo(condition.Key, condition.Value);
                }

                var snapshot = await query.GetSnapshotAsync();

                var documents = new List<T>();
                foreach (var doc in snapshot.Documents)
                {
                    if (doc.Exists)
                    {
                        var item = doc.ConvertTo<T>();
                        documents.Add(item);
                    }
                }

                return documents;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting documents by fields: {ex.Message}");
            }
        }

        // Query builder için advanced filtering (ihtiyaç duyarsanız)
        public async Task<IEnumerable<T>> GetDocumentsWithCustomQuery<T>(string collectionName, Func<CollectionReference, Query> queryBuilder)
        {
            try
            {
                var collection = _db.Collection(collectionName);
                var query = queryBuilder(collection);
                var snapshot = await query.GetSnapshotAsync();

                var documents = new List<T>();
                foreach (var doc in snapshot.Documents)
                {
                    if (doc.Exists)
                    {
                        var item = doc.ConvertTo<T>();
                        documents.Add(item);
                    }
                }

                return documents;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting documents with custom query: {ex.Message}");
            }
        }
        public async Task<string> AddDocumentToSubCollection<T>(string collectionName, string docId, string subCollectionName, T data)
        {
            try
            {
                var subCollectionRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName);
                var docRef = subCollectionRef.Document();

                await docRef.SetAsync(data);
                return docRef.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding document to subcollection: {ex.Message}");
            }
        }

        public async Task<string> AddDocumentToSubCollectionWithId<T>(string collectionName, string docId, string subCollectionName, string subDocId, T data)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(subDocId);

                await docRef.SetAsync(data);
                return docRef.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding document to subcollection: {ex.Message}");
            }
        }

        public async Task<IEnumerable<T>> GetSubCollectionDocuments<T>(string collectionName, string docId, string subCollectionName)
        {
            try
            {
                var subCollectionRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName);
                var snapshot = await subCollectionRef.GetSnapshotAsync();

                var documents = new List<T>();
                foreach (var doc in snapshot.Documents)
                {
                    if (doc.Exists)
                    {
                        var item = doc.ConvertTo<T>();
                        documents.Add(item);
                    }
                }

                return documents;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting subcollection documents: {ex.Message}");
            }

        }
    }
} 