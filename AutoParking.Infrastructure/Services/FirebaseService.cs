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
        public async Task<string> CreateDocumentAsync<T>(string collectionPath, T data) where T : class
        {
            var collectionRef = GetCollectionReference(collectionPath);
            var docRef = await collectionRef.AddAsync(data);
            return docRef.Id;
        }


        public async Task UpdateDocument<T>(string collectionName, string documentId, T data)
        {
            try
            {

                var docRef = _db.Collection(collectionName).Document(documentId);
                Console.WriteLine("DOCUMENT REF : " + docRef);
                Console.WriteLine("DATA : " + data);
                await docRef.SetAsync(data, SetOptions.MergeAll);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Update Document Hatası " + ex);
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
        public async Task UpdateSubCollectionDocument<T>(string collectionName, string docId, string subCollectionName, string subDocId, T data)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(subDocId);
                await docRef.SetAsync(data, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating subcollection document: {ex.Message}");
            }
        }

        // SubCollection'daki bir dokümanı silme
        public async Task DeleteSubCollectionDocument(string collectionName, string docId, string subCollectionName, string subDocId)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(subDocId);
                await docRef.DeleteAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting subcollection document: {ex.Message}");
            }
        }

        // SubCollection'daki tek bir dokümanı getirme
        public async Task<T?> GetSubCollectionDocument<T>(string collectionName, string docId, string subCollectionName, string subDocId)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(subDocId);
                var snapshot = await docRef.GetSnapshotAsync();
                return snapshot.Exists ? snapshot.ConvertTo<T>() : default;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting subcollection document: {ex.Message}");
            }
        }

        // SubCollection'daki dokümanları field değerine göre getirme
        public async Task<IEnumerable<T>> GetSubCollectionDocumentsByField<T>(string collectionName, string docId, string subCollectionName, string fieldPath, object value)
        {
            try
            {
                var subCollectionRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName);
                var query = subCollectionRef.WhereEqualTo(fieldPath, value);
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
                throw new Exception($"Error getting subcollection documents by field: {ex.Message}");
            }
        }

        // Tüm SubCollection'ı silme (tüm dokümanları tek tek siler)
        public async Task DeleteEntireSubCollection(string collectionName, string docId, string subCollectionName)
        {
            try
            {
                var subCollectionRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName);
                var snapshot = await subCollectionRef.GetSnapshotAsync();

                // Firestore'da collection'ı direkt silme özelliği yok, tüm dokümanları tek tek silmek gerekiyor
                var batch = _db.StartBatch();
                foreach (var doc in snapshot.Documents)
                {
                    batch.Delete(doc.Reference);
                }

                await batch.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting entire subcollection: {ex.Message}");
            }
        }

        public async Task BatchUpdateCollectionDocuments<T>(string collectionName, Dictionary<string, T> documentsToUpdate)
        {
            try
            {
                var batch = _db.StartBatch();

                foreach (var kvp in documentsToUpdate)
                {
                    var docRef = _db.Collection(collectionName).Document(kvp.Key);
                    Console.WriteLine("DOCUMENT : " + documentsToUpdate.Values);
                    batch.Set(docRef, kvp.Value, SetOptions.MergeAll);
                }

                await batch.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error batch updating collection documents: {ex.Message}");
            }
        }

        // SubCollection'daki dokümanları batch ile güncelleme
        public async Task BatchUpdateSubCollectionDocuments<T>(string collectionName, string docId, string subCollectionName, Dictionary<string, T> documentsToUpdate)
        {
            try
            {
                var batch = _db.StartBatch();

                foreach (var kvp in documentsToUpdate)
                {
                    var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(kvp.Key);
                    batch.Set(docRef, kvp.Value, SetOptions.MergeAll);
                }

                await batch.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error batch updating subcollection documents: {ex.Message}");
            }
        }

        // SubCollection'daki dokümanları batch ile silme
        public async Task BatchDeleteSubCollectionDocuments(string collectionName, string docId, string subCollectionName, List<string> documentIds)
        {
            try
            {
                var batch = _db.StartBatch();

                foreach (var documentId in documentIds)
                {
                    var docRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName).Document(documentId);
                    batch.Delete(docRef);
                }

                await batch.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error batch deleting subcollection documents: {ex.Message}");
            }
        }

        public async Task<int> DeleteDocumentsByField<T>(string collectionName, string fieldName, T fieldValue)
        {
            try
            {
                // İlk olarak eşleşen dökümanları buluyoruz
                var query = _db.Collection(collectionName).WhereEqualTo(fieldName, fieldValue);
                var querySnapshot = await query.GetSnapshotAsync();

                if (querySnapshot.Count == 0)
                {
                    return 0; // Silinecek döküman bulunamadı
                }

                // Batch ile silme işlemi
                var batch = _db.StartBatch();

                foreach (var document in querySnapshot.Documents)
                {
                    batch.Delete(document.Reference);
                }

                await batch.CommitAsync();

                return querySnapshot.Count; // Silinen döküman sayısını döndür
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting documents by field {fieldName}: {ex.Message}");
            }
        }
        
        public async Task DeleteSubCollectionWithConditionAsync(string fullPath, Func<DocumentSnapshot, bool> condition)
        {
            var collectionRef = _db.Collection(fullPath);
            var snapshot = await collectionRef.GetSnapshotAsync();

            var batch = _db.StartBatch();
            int deleteCount = 0;

            foreach (var document in snapshot.Documents)
            {
                if (condition(document))
                {
                    batch.Delete(document.Reference);
                    deleteCount++;
                }

                // Firestore batch limiti 500, her 500'de bir commit yap
                if (deleteCount >= 500)
                {
                    await batch.CommitAsync();
                    batch = _db.StartBatch();
                    deleteCount = 0;
                }
            }

            if (deleteCount > 0)
            {
                await batch.CommitAsync();
            }
        }
        private CollectionReference GetCollectionReference(string collectionPath)
        {
            var pathParts = collectionPath.Split('/');
            CollectionReference collectionRef = null;

            for (int i = 0; i < pathParts.Length; i++)
            {
                if (i % 2 == 0)
                {
                    if (collectionRef == null)
                    {
                        collectionRef = _db.Collection(pathParts[i]);
                    }
                    else
                    {
                        collectionRef = collectionRef.Document(pathParts[i - 1]).Collection(pathParts[i]);
                    }
                }
            }

            return collectionRef;
        }

        // FirebaseService.cs içine bu metodu ekle
        public async Task DeleteSubCollectionRecursive(string collectionName, string docId, string subCollectionName)
        {
            try
            {
                var subCollectionRef = _db.Collection(collectionName).Document(docId).Collection(subCollectionName);
                var snapshot = await subCollectionRef.GetSnapshotAsync();

                foreach (var doc in snapshot.Documents)
                {
                    // Her dokümanın alt koleksiyonlarını kontrol et ve sil
                    var subCollections = await doc.Reference.ListCollectionsAsync().ToListAsync();
                    
                    foreach (var subCol in subCollections)
                    {
                        await DeleteCollectionRecursive(subCol);
                    }

                    // Dokümanı sil
                    await doc.Reference.DeleteAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting subcollection recursively: {ex.Message}");
            }
        }

        // Yardımcı metod - herhangi bir collection referansını recursive siler
        private async Task DeleteCollectionRecursive(CollectionReference collectionRef)
        {
            try
            {
                var snapshot = await collectionRef.GetSnapshotAsync();

                foreach (var doc in snapshot.Documents)
                {
                    // Alt koleksiyonları kontrol et
                    var subCollections = await doc.Reference.ListCollectionsAsync().ToListAsync();
                    
                    foreach (var subCol in subCollections)
                    {
                        await DeleteCollectionRecursive(subCol);
                    }

                    // Dokümanı sil
                    await doc.Reference.DeleteAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting collection recursively: {ex.Message}");
            }
        }

        public async Task IncrementFields(string collectionName, string documentId, Dictionary<string, double> increments)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(documentId);
                var updates = new Dictionary<string, object>();
                foreach (var kvp in increments)
                    updates[kvp.Key] = FieldValue.Increment(kvp.Value); // "Earnings.TotalEarnings" gibi nested path

                await docRef.UpdateAsync(updates);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error incrementing fields: {ex.Message}");
            }
        }

        // Girişte spot rezerve et: dolu değilse 1 azalt ve true dön, dolu ise false dön
        public async Task<bool> TryDecrementAvailableSpotsAsync(string collectionName, string docId)
        {
            return await _db.RunTransactionAsync(async transaction =>
            {
                var docRef = _db.Collection(collectionName).Document(docId);
                var snapshot = await transaction.GetSnapshotAsync(docRef);

                if (!snapshot.Exists || !snapshot.ContainsField("Info.AvailableSpots"))
                    return false;

                var available = snapshot.GetValue<int>("Info.AvailableSpots");

                if (available <= 0)
                    return false; // otopark dolu

                transaction.Update(docRef, "Info.AvailableSpots", available - 1);
                return true;
            });
        }

        // Çıkışta spot serbest bırak: TotalSpots'u aşmadan 1 artır
        public async Task IncrementAvailableSpotsAsync(string collectionName, string docId)
        {
            await _db.RunTransactionAsync(async transaction =>
            {
                var docRef = _db.Collection(collectionName).Document(docId);
                var snapshot = await transaction.GetSnapshotAsync(docRef);

                if (!snapshot.Exists || !snapshot.ContainsField("Info.AvailableSpots"))
                    return false;

                var available = snapshot.GetValue<int>("Info.AvailableSpots");
                var total = snapshot.ContainsField("Info.TotalSpots")
                    ? snapshot.GetValue<int>("Info.TotalSpots")
                    : int.MaxValue;

                // Sadece üst sınırı aşmıyorsa artır; zaten max ise dokunma (çakışma engeli)
                if (available < total)
                    transaction.Update(docRef, "Info.AvailableSpots", available + 1);

                return true;
            });
        }

        public async Task IncrementOrCreateFields(string collectionName, string documentId, Dictionary<string, object> baseFields, Dictionary<string, double> increments)
        {
            try
            {
                var docRef = _db.Collection(collectionName).Document(documentId);

                var data = new Dictionary<string, object>(baseFields);
                foreach (var kvp in increments)
                    data[kvp.Key] = FieldValue.Increment(kvp.Value);

                await docRef.SetAsync(data, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error incrementing/creating fields: {ex.Message}");
            }
        }

    }
} 