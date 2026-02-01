using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IParkSpotService
    {
        public Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot parkingSpot,string userId);
        public Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId);
        public Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots,string userId);
        Task<ParkingSpot> GetParkingSpotByIdAsync(string autoParkId, string spotId);
        Task<bool> DeleteParkingSpotAsync(string autoParkId, string spotId,string userId);
        Task<bool> DeleteAllParkingSpotsAsync(string autoParkId,string userId);
        Task DeleteCurrentRental(string autoParkId, string parkSpotId,string userId);
        Task<string> CreateRentalAsync(string autoParkId, string parkSpotId, RentalTime rental,string userId);

        Task<bool> ToggleParkingSpotStatusAsync(string autoParkId, string spotId, bool isActive,string userId);
        }
} 