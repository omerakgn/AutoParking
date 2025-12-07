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
        private readonly string autoparkCollection;
        private readonly string workerCollection;

        public WorkerService(FirestoreDb firestoreDb, IConfiguration configuration, IFirebaseService firebaseService,IAuthUserService authUserService)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            _authUserService = authUserService;
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            workerCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "";
        }

        public async Task<string> CreateWorker(string autoParkId, Worker worker)
        {
            worker.Id = Guid.NewGuid().ToString();
            worker.CreatedAt = DateTime.UtcNow;
            worker.AutoParkId = autoParkId;

            
            return await _firebaseService.AddDocumentWithDocId(workerCollection, worker.Id, worker);

        }
        public async Task<string> CreateWorkerWithId(string autoParkId, Worker worker, string workerId)
        {
            worker.Id = workerId;
            worker.CreatedAt = DateTime.UtcNow;
            worker.AutoParkId = autoParkId;

           
            var docId = await _firebaseService.AddDocumentWithDocId(workerCollection, workerId, worker);
             Console.WriteLine("Çalışan AUTH DA OLIŞTI 1111");
            await _authUserService.CreateAuthAsync(workerId, worker, "worker");
            Console.WriteLine("Çalışan AUTH DA OLIŞTI");
            return workerId;

        }

        public async Task<Worker> GetWorkerById(string workerId)
        {
            var worker = await _firebaseService.GetDocument<Worker>(workerCollection, workerId);


            if (worker == null)
                throw new Exception("Çalışan bulunamadı");

            return worker;
        }

        public async Task<List<Worker>> GetAllWorkers(string autoParkId)
        {
            try
            { 
                var workers = await _firebaseService.GetDocumentsByField<Worker>(workerCollection, "AutoParkId", autoParkId);

              foreach (var worker in workers)
                {
                    Console.WriteLine($"GetAllWorkers - Worker: {worker.Name}, ID: '{worker.Id}'");
                }
            return workers.ToList();
                
            }catch (Exception ex)
            {
                Console.WriteLine($"Error Getting All Workers: {ex.Message}");
                throw new Exception($"Error Getting All Workers: {ex.Message}");
            }
           
        }

        public async Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker)
        {
            try
            {
                var existing = await GetWorkerById(workerId);
                if (existing == null)
                    throw new Exception("Güncellenecek çalışan bulunamadı");

                worker.Id = workerId;
                worker.CreatedAt = existing.CreatedAt;
                worker.UpdatedAt = DateTime.UtcNow;
                worker.AutoParkId = autoParkId;
                await _firebaseService.UpdateDocument(workerCollection, workerId, worker);
                await _authUserService.UpdateAsync(workerId, worker);
                
                return true;
            }catch (Exception ex)
            {
                return false;
                
            }
          
        }

        public async Task<bool> DeleteWorker(string workerId)
        {
            // Mevcut çalışanın var olup olmadığını kontrol et
            var existing = await GetWorkerById(workerId);
            if (existing == null)
                throw new Exception("Silinecek çalışan bulunamadı");

            await _firebaseService.DeleteDocument(workerCollection, workerId);

            return true;
        }

        // Bulk Operations
        public async Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers)
        {
            foreach (var worker in workers)
            {

                worker.CreatedAt = DateTime.UtcNow;

                Console.WriteLine("WORKER EMAİL : ", worker.Email);
                
            }


            var workerDict = workers.ToDictionary(w => w.Id, w => w);

            await _firebaseService.BatchUpdateCollectionDocuments(
                workerCollection,
                workerDict);

            return workers;
        }

        public async Task<bool> DeleteAllWorkers(string autoParkId)
        {

            await _firebaseService.DeleteDocumentsByField(workerCollection, "AutoParkId", autoParkId);

            return true;
        }


        public async Task<string> GetAutoParkIdByWorkerId(string workerId)
        {
            try
            {
                Console.WriteLine("WORKER ID : " + workerId);
                var worker = await GetWorkerById(workerId);

                return worker.AutoParkId;
                
            }catch (Exception ex)
            {
                throw new Exception($"Error Getting AutoParkId By WorkerId : {ex.Message}");
            }

        }

        
    }
}