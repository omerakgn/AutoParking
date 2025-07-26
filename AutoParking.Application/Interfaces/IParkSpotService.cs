using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IParkSpotService
    {
        public Task<string> CreateParkingSpotAsync(string autoParkId, ParkingSpot parkingSpot);
        public Task<List<ParkingSpot>> GetParkingSpotsByAutoParkIdAsync(string autoParkId);

        public Task CreateBulkParkingSpotsAsync(string autoParkId, List<ParkingSpot> parkingSpots);
    }
} 