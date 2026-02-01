using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Interfaces
{
    public interface IAutoParkService
    {
        Task<IEnumerable<AutoPark>> GetAllAutoParks();
        Task<AutoPark?> GetAutoParkByIdAsync(string id);  
        Task<string> CreateAutoParkWithToken(AutoPark autoPark, string token);
        Task UpdateAutoPark(string id, AutoPark autoPark, string userId);
        Task<bool> DeleteAutoPark(string id, string userId);
        Task<IEnumerable<AutoPark>> GetParkingLotsByOwnerIdAsync(string ownerId);
        Task<IEnumerable<AutoPark>> GetParkingLotsByTokenAsync(string token);
        Task<IEnumerable<AutoPark>> GetActiveParkingLotsByOwnerIdAsync(string ownerId);
        

    }
}  