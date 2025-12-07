using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IParkSpotService
    {
        public Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot parkingSpot);
        public Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId);
        public Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots);
        Task<ParkingSpot> GetParkingSpotByIdAsync(string autoParkId, string spotId);
        Task<bool> DeleteParkingSpotAsync(string autoParkId, string spotId);
        Task<bool> DeleteAllParkingSpotsAsync(string autoParkId);
        Task DeleteCurrentRental(string autoParkId, string parkSpotId);
        Task<string> CreateRentalAsync(string autoParkId, string parkSpotId, RentalTime rental);

        Task<bool> ToggleParkingSpotStatusAsync(string autoParkId, string spotId, bool isActive);
        }
} 