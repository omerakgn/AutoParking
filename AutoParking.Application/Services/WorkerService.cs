using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;
        private readonly string workerCollection;

        public WorkerService(FirestoreDb firestoreDb, IConfiguration configuration,IFirebaseService firebaseService)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            workerCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
        }

        public async Task<string> CreateWorker(string autoParkId, Worker worker)
        {
            worker.Id = Guid.NewGuid().ToString();
            worker.CreatedAt = DateTime.UtcNow;

            return await _firebaseService.AddDocumentToSubCollectionWithId(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                worker.Id, 
                worker);
        }

        public async Task<Worker> GetWorkerById(string autoParkId, string workerId)
        {
            var worker = await _firebaseService.GetSubCollectionDocument<Worker>(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                workerId);

            if (worker == null)
                throw new Exception("Çalışan bulunamadı");

            return worker;
        }

        public async Task<List<Worker>> GetAllWorkers(string autoParkId)
        {
            var workers = await _firebaseService.GetSubCollectionDocuments<Worker>(
                autoparkCollection, 
                autoParkId, 
                workerCollection);

            return workers.ToList();
        }

        public async Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker)
        {
            // Mevcut çalışanın var olup olmadığını kontrol et
            var existing = await GetWorkerById(autoParkId, workerId);
            if (existing == null)
                throw new Exception("Güncellenecek çalışan bulunamadı");

            worker.Id = workerId;
            worker.CreatedAt = existing.CreatedAt;
            worker.UpdatedAt = DateTime.UtcNow;

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                workerId, 
                worker);

            return true;
        }

        public async Task<bool> DeleteWorker(string autoParkId, string workerId)
        {
            // Mevcut çalışanın var olup olmadığını kontrol et
            var existing = await GetWorkerById(autoParkId, workerId);
            if (existing == null)
                throw new Exception("Silinecek çalışan bulunamadı");

            await _firebaseService.DeleteSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                workerId);

            return true;
        }

        // Bulk Operations
        public async Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers)
        {
            foreach (var worker in workers)
            {
                worker.Id = Guid.NewGuid().ToString();
                worker.CreatedAt = DateTime.UtcNow;
            }

            var workerDict = workers.ToDictionary(w => w.Id, w => w);
            await _firebaseService.BatchUpdateSubCollectionDocuments(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                workerDict);

            return workers;
        }

        public async Task<bool> DeleteAllWorkers(string autoParkId)
        {
            await _firebaseService.DeleteEntireSubCollection(
                autoparkCollection, 
                autoParkId, 
                workerCollection);
            return true;
        }

        // Diğer metodlar...
        public async Task<List<Worker>> GetWorkersByName(string autoParkId, string name)
        {
            var workers = await _firebaseService.GetSubCollectionDocumentsByField<Worker>(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                "Name", 
                name);

            return workers.ToList();
        }

        public async Task<Worker?> GetWorkerByPhoneNumber(string autoParkId, string phoneNumber)
        {
            var workers = await _firebaseService.GetSubCollectionDocumentsByField<Worker>(
                autoparkCollection, 
                autoParkId, 
                workerCollection, 
                "PhoneNumber", 
                phoneNumber);

            return workers.FirstOrDefault();
        }

        public async Task<int> GetWorkerCount(string autoParkId)
        {
            var workers = await _firebaseService.GetSubCollectionDocuments<Worker>(
                autoparkCollection, 
                autoParkId, 
                workerCollection);

            return workers.Count();
        }
    }
}