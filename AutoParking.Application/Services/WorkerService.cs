using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;
        private readonly string workerCollection;

        public WorkerService(FirestoreDb firestoreDb, IConfiguration configuration)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            workerCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
        }

        public async Task<string> CreateWorker(string autoParkId, Worker worker)
        {
            try
            {
                // Firestore otomatik ID oluşturma
                var newDocRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection)
                    .Document();

                worker.Id = newDocRef.Id;

                await newDocRef.SetAsync(worker);

                return worker.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Alt koleksiyon olarak çalışan eklenemedi: {ex.Message}");
            }
        }

        public async Task<Worker> GetWorkerById(string autoParkId, string workerId)
        {
            try
            {
                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection)
                    .Document(workerId);

                var snapshot = await docRef.GetSnapshotAsync();

                if (!snapshot.Exists)
                {
                    throw new Exception("Çalışan bulunamadı");
                }

                return snapshot.ConvertTo<Worker>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Çalışan getirilirken hata: {ex.Message}");
            }
        }

        public async Task<List<Worker>> GetAllWorkers(string autoParkId)
        {
            try
            {
                var collection = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection);

                var snapshot = await collection.OrderBy("Name").GetSnapshotAsync();

                return snapshot.Documents
                    .Select(doc => doc.ConvertTo<Worker>())
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Çalışanlar getirilirken hata: {ex.Message}");
            }
        }

        public async Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker)
        {
            try
            {
                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection)
                    .Document(workerId);

                // Mevcut çalışanın var olup olmadığını kontrol et
                var snapshot = await docRef.GetSnapshotAsync();
                if (!snapshot.Exists)
                {
                    throw new Exception("Güncellenecek çalışan bulunamadı");
                }

                // ID'yi koruyup güncelleme yap
                worker.Id = workerId;

                await docRef.SetAsync(worker, SetOptions.MergeAll);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Çalışan güncellenirken hata: {ex.Message}");
            }
        }

        public async Task<bool> DeleteWorker(string autoParkId, string workerId)
        {
            try
            {
                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection)
                    .Document(workerId);

                // Mevcut çalışanın var olup olmadığını kontrol et
                var snapshot = await docRef.GetSnapshotAsync();
                if (!snapshot.Exists)
                {
                    throw new Exception("Silinecek çalışan bulunamadı");
                }

                await docRef.DeleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Çalışan silinirken hata: {ex.Message}");
            }
        }

        // Ek yardımcı metodlar
        public async Task<List<Worker>> GetWorkersByName(string autoParkId, string name)
        {
            try
            {
                var collection = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection);

                var query = collection.WhereEqualTo("Name", name);
                var snapshot = await query.GetSnapshotAsync();

                return snapshot.Documents
                    .Select(doc => doc.ConvertTo<Worker>())
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"İsim göre çalışanlar getirilirken hata: {ex.Message}");
            }
        }

        public async Task<Worker?> GetWorkerByPhoneNumber(string autoParkId, string phoneNumber)
        {
            try
            {
                var collection = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection);

                var query = collection.WhereEqualTo("PhoneNumber", phoneNumber);
                var snapshot = await query.GetSnapshotAsync();

                var worker = snapshot.Documents.FirstOrDefault();
                return worker?.ConvertTo<Worker>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Telefon numarasına göre çalışan getirilirken hata: {ex.Message}");
            }
        }

        public async Task<int> GetWorkerCount(string autoParkId)
        {
            try
            {
                var collection = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(workerCollection);

                var snapshot = await collection.GetSnapshotAsync();

                return snapshot.Count;
            }
            catch (Exception ex)
            {
                throw new Exception($"Çalışan sayısı alınırken hata: {ex.Message}");
            }
        }
    }
}