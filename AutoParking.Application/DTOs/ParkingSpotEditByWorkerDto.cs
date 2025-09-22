namespace AutoParking.Application.DTOs
{

    public class ParkingSpotEditByWorkerDto
    {
        public string? Id { get; set; }
        public required string SpotNumber { get; set; }
        public required bool IsOccupied { get; set; }
        public string? VehicleId { get; set; }
        public DateTime? OccupiedSince { get; set; }
        public string? OccupiedBy { get; set; }
        public DateTime? FreedAt { get; set; }
        public bool IsActive{ get; set; }    

    }

}