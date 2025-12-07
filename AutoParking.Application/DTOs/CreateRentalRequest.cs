namespace AutoParking.Application.DTOs
{
    public class CreateRentalRequest
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ParkingSpotType SpotType { get; set; }
        public string VehicleId { get; set; }
        public string? OccupiedBy { get; set; }
    }
}