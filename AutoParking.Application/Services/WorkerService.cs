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
        private readonly IAuthUserService _authUserService;
        private readonly IAuditLogService _auditLogService; // EKLENDİ

        private readonly string autoparkCollection;
        private readonly string workerCollection;

        public WorkerService(
            FirestoreDb firestoreDb, 
            IConfiguration configuration, 
            IFirebaseService firebaseService,
            IAuthUserService authUserService,
            IAuditLogService auditLogService) // CONSTRUCTOR GÜNCELLENDİ
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            _authUserService = authUserService;
            _auditLogService = auditLogService;
            
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            workerCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
        }

        // --- LOGLANACAK (Create) ---
        public async Task<string> CreateWorker(string autoParkId, Worker worker, string userId)
        {
            worker.Id = Guid.NewGuid().ToString();
            worker.CreatedAt = DateTime.UtcNow;
            worker.AutoParkId = autoParkId;
            
            var result = await _firebaseService.AddDocumentWithDocId(workerCollection, worker.Id, worker);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateWorker",
                collection: workerCollection,
                docId: worker.Id,
                oldValue: null,
                newValue: worker
            );

            return result;
        }

        // --- LOGLANACAK (Create with ID) ---
        public async Task<string> CreateWorkerWithId(string autoParkId, Worker worker, string workerId, string userId)
        {
            worker.Id = workerId;
            worker.CreatedAt = DateTime.UtcNow;
            worker.AutoParkId = autoParkId;

            var docId = await _firebaseService.AddDocumentWithDocId(workerCollection, workerId, worker);
            
            Console.WriteLine("Çalışan AUTH DA OLIŞTI 1111");
            await _authUserService.CreateAuthAsync(workerId, worker, "worker");
            Console.WriteLine("Çalışan AUTH DA OLIŞTI");

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateWorkerWithId",
                collection: workerCollection,
                docId: workerId,
                oldValue: null,
                newValue: worker
            );

            return workerId;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<Worker> GetWorkerById(string workerId)
        {
            var worker = await _firebaseService.GetDocument<Worker>(workerCollection, workerId);

            if (worker == null)
                throw new Exception("Çalışan bulunamadı");

            return worker;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<List<Worker>> GetAllWorkers(string autoParkId)
        {
            try
            { 
                var workers = await _firebaseService.GetDocumentsByField<Worker>(workerCollection, "AutoParkId", autoParkId);
                // Console writeline'ları production için azaltabilirsin
                return workers.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Getting All Workers: {ex.Message}");
                throw new Exception($"Error Getting All Workers: {ex.Message}");
            }
        }

        // --- LOGLANACAK (Update) ---
        public async Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker, string userId)
        {
            try
            {
                var existing = await GetWorkerById(workerId);
                if (existing == null)
                    throw new Exception("Güncellenecek çalışan bulunamadı");

                // Eski değeri sakla
                var oldValue = new { Name = existing.Name, Surname = existing.Surname, Phone = existing.PhoneNumber };

                worker.Id = workerId;
                worker.CreatedAt = existing.CreatedAt;
                worker.UpdatedAt = DateTime.UtcNow;
                worker.AutoParkId = autoParkId;
                
                await _firebaseService.UpdateDocument(workerCollection, workerId, worker);
                await _authUserService.UpdateAsync(workerId, worker);
                
                // LOGLAMA
                _ = _auditLogService.LogAsync(
                    userId: userId,
                    action: "UpdateWorker",
                    collection: workerCollection,
                    docId: workerId,
                    oldValue: oldValue,
                    newValue: worker
                );

                return true;
            }
            catch (Exception ex)
            {
                // Log hatayı yutmamalı ama return false dönüyor
                return false; 
            }
        }

        // --- LOGLANACAK (Delete) ---
        public async Task<bool> DeleteWorker(string workerId, string userId)
        {
            var existing = await GetWorkerById(workerId);
            if (existing == null)
                throw new Exception("Silinecek çalışan bulunamadı");

            await _firebaseService.DeleteDocument(workerCollection, workerId);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteWorker",
                collection: workerCollection,
                docId: workerId,
                oldValue: existing,
                newValue: null
            );

            return true;
        }

        // --- LOGLANACAK (Bulk) ---
        public async Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers, string userId)
        {
            foreach (var worker in workers)
            {
                worker.CreatedAt = DateTime.UtcNow;
            }

            var workerDict = workers.ToDictionary(w => w.Id, w => w);

            await _firebaseService.BatchUpdateCollectionDocuments(
                workerCollection,
                workerDict);

            // ÖZET LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateBulkWorkers",
                collection: workerCollection,
                docId: autoParkId,
                oldValue: null,
                newValue: new { Count = workers.Count }
            );

            return workers;
        }

        // --- LOGLANACAK (Delete All) ---
        public async Task<bool> DeleteAllWorkers(string autoParkId, string userId)
        {
            await _firebaseService.DeleteDocumentsByField(workerCollection, "AutoParkId", autoParkId);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteAllWorkers",
                collection: workerCollection,
                docId: autoParkId,
                oldValue: null,
                newValue: "All Deleted"
            );

            return true;
        }

        // --- LOGLANMAYACAK (Read) ---
        public async Task<string> GetAutoParkIdByWorkerId(string workerId)
        {
            try
            {
                var worker = await GetWorkerById(workerId);
                return worker.AutoParkId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error Getting AutoParkId By WorkerId : {ex.Message}");
            }
        }
    }
}