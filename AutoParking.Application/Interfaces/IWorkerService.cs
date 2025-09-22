using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IWorkerService
    {
        Task<string> CreateWorker(string autoParkId, Worker worker);
        Task<Worker> GetWorkerById(string autoParkId, string workerId);
        Task<List<Worker>> GetAllWorkers(string autoParkId);
        Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker);
        Task<bool> DeleteWorker(string autoParkId, string workerId);
        Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers);
        Task<bool> DeleteAllWorkers(string autoParkId);
        
        // Ek yardımcı metodlar
        Task<List<Worker>> GetWorkersByName(string autoParkId, string name);
        Task<Worker?> GetWorkerByPhoneNumber(string autoParkId, string phoneNumber);
        Task<int> GetWorkerCount(string autoParkId);
    }
}