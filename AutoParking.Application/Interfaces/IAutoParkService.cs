using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Interfaces
{
    public interface IAutoParkService
    {
        Task<IEnumerable<AutoPark>> GetAllAutoParks();
        Task<AutoPark?> GetAutoPark(string id);
        Task<string> CreateAutoParkWithToken(AutoPark autoPark, string token);
        Task UpdateAutoPark(string id, AutoPark autoPark);
        Task<IEnumerable<AutoPark>> GetParkingLotsByOwnerIdAsync(string ownerId);
        Task<IEnumerable<AutoPark>> GetParkingLotsByTokenAsync(string token);
        Task<IEnumerable<AutoPark>> GetActiveParkingLotsByOwnerIdAsync(string ownerId);
        Task<string> CreateCompleteAutoPark(AutoPark autoPark, List<Pricing> pricingList, List<Worker> workers, List<ParkingSpot> parkingSpots, List<IFormFile> workerDocuments);
        Task<UserDocument> UploadWorkerDocumentAsync(IFormFile file, string autoParkId, string workerId);
        Task<string> CreateCompleteAutoParkWithToken(AutoPark autoPark,List<Pricing> pricingList,List<Worker> workers,List<ParkingSpot> parkingSpots,List<IFormFile> workerDocuments,string token);
    }
} 