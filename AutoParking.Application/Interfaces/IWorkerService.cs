using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IWorkerService
    {
        Task<string> CreateWorker(string autoParkId, Worker worker,string userId);
        Task<Worker> GetWorkerById(string workerId);
        Task<List<Worker>> GetAllWorkers(string autoParkId);
        Task<bool> UpdateWorker(string autoParkId, string workerId, Worker worker,string userId);
        Task<bool> DeleteWorker(string workerId,string userId);
        Task<List<Worker>> CreateBulkWorkers(string autoParkId, List<Worker> workers,string userId);
        Task<bool> DeleteAllWorkers(string autoParkId, string userId);
        Task<string> GetAutoParkIdByWorkerId(string workerId);
        Task<string> CreateWorkerWithId(string autoParkId, Worker worker, string workerId,string userId);
        
    }
}