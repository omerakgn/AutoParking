using System.Text.Json.Serialization;

namespace AutoParking.Application.DTOs
{
    public class AutoParkInfoDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;
        
        [JsonPropertyName("district")]
        public string District { get; set; } = string.Empty;
        
        [JsonPropertyName("parkingFloors")]
        public int ParkingFloors { get; set; }

        [JsonPropertyName("latitude")]
        public double? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double? Longitude { get; set; }

        [JsonPropertyName("totalSpots")]
        public int TotalSpots { get; set; }

        [JsonPropertyName("availableSpots")]
        public int AvailableSpots { get; set; }

        [JsonPropertyName("totalBicycleSpots")]
        public int? TotalBicycleSpots { get; set; }

        [JsonPropertyName("availableBicycleSpots")]
        public int? AvailableBicycleSpots { get; set; }

        [JsonPropertyName("totalMotorcycleSpots")]
        public int? TotalMotorcycleSpots { get; set; }

        [JsonPropertyName("availableMotorcycleSpots")]
        public int? AvailableMotorcycleSpots { get; set; }

        [JsonPropertyName("totalTruckSpots")]
        public int? TotalTruckSpots { get; set; }

        [JsonPropertyName("availableTruckSpots")]
        public int? AvailableTruckSpots { get; set; }

        [JsonPropertyName("totalCarSpots")]
        public int? TotalCarSpots { get; set; }

        [JsonPropertyName("availableCarSpots")]
        public int? AvailableCarSpots { get; set; }

        [JsonPropertyName("totalElectricCarSpots")]
        public int? TotalElectricCarSpots { get; set; }

        [JsonPropertyName("availableElectricCarSpots")]
        public int? AvailableElectricCarSpots { get; set; }

        [JsonPropertyName("totalDisabledCarSpots")]
        public int? TotalDisabledCarSpots { get; set; }

        [JsonPropertyName("availableDisabledCarSpots")]
        public int? AvailableDisabledCarSpots { get; set; }

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }

        [JsonPropertyName("ownerId")]
        public string? OwnerId { get; set; }

        [JsonPropertyName("hasChargingStation")]
        public bool HasChargingStation { get; set; }

        [JsonPropertyName("hasBicycleSlot")]
        public bool HasBicycleSlot { get; set; }

        [JsonPropertyName("hasCarWash")]
        public bool HasCarWash { get; set; }

        [JsonPropertyName("hasSecurity")]
        public bool HasSecurity { get; set; }

        [JsonPropertyName("hasDisabledSlot")]
        public bool HasDisabledSlot { get; set; }

        [JsonPropertyName("hasMotorcycleSlot")]
        public bool HasMotorcycleSlot { get; set; }

        [JsonPropertyName("hasTruckSlot")]
        public bool HasTruckSlot{ get; set; }

        [JsonPropertyName("hasToilet")]
        public bool HasToilet { get; set; }

        [JsonPropertyName("hasMosque")]
        public bool HasMosque { get; set; }

        [JsonPropertyName("isFree")]
        public bool IsFree { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt{ get; set; }
    }
}