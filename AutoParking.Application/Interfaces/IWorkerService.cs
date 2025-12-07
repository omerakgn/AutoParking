using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IWorkerService
    {
        Task<string> CreateWorker(string autoParkId, Worker worker);
        Task<Worker> GetWorkerById(string workerId);
        Task<List<Worker>> GetAllWorkers(string autoParkId);
        Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker);
        Task<bool> DeleteWorker(string workerId);
        Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers);
        Task<bool> DeleteAllWorkers(string autoParkId);
        Task<string> GetAutoParkIdByWorkerId(string workerId);
        Task<string> CreateWorkerWithId(string autoParkId, Worker worker, string workerId);
        
    }
}