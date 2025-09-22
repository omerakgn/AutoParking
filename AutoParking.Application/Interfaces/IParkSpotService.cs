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
        Task<bool> UpdateParkingSpotAsync(string autoParkId, string spotId, ParkingSpotEditByWorkerDto spot);
        Task<bool> DeleteParkingSpotAsync(string autoParkId, string spotId);
        Task<bool> DeleteAllParkingSpotsAsync(string autoParkId);
        
        }
} 