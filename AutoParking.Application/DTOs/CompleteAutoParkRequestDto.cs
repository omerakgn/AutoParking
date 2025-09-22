using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.DTOs
{
    public class CompleteAutoParkRequestDto
    {
         public string Id { get; set; }
        
        // Ana AutoPark verisi
        public AutoParkRequestDto AutoParkData { get; set; }
        
        // Yeni yüklenecek fotoğraflar
        public List<IFormFile> ParkingLotImages { get; set; } = new List<IFormFile>();
        
        // Mevcut fotoğraflar (Update işleminde kullanılır)
        public List<ExistingImageDto> ExistingImages { get; set; } = new List<ExistingImageDto>();
        
        // Pricing verileri (ID'ler dahil update için)
        public List<PricingDto> Pricing { get; set; } = new List<PricingDto>();
        
        // Worker verileri (ID'ler dahil update için)
        public List<WorkerDto> Workers { get; set; } = new List<WorkerDto>();
        
        // Worker dökümanları (sırayla workers ile eşleşir)
        public List<IFormFile> WorkerDocuments { get; set; } = new List<IFormFile>();
        
        // ParkingSpot verileri (ID'ler dahil update için)
        public List<ParkingSpotDto> ParkingSpots { get; set; } = new List<ParkingSpotDto>();
        
        // İşlem türü belirleme helper'ları
        public bool IsCreateOperation => string.IsNullOrEmpty(Id);
        public bool IsUpdateOperation => !string.IsNullOrEmpty(Id);
        public bool HasNewImages => ParkingLotImages != null && ParkingLotImages.Any();
        public bool HasExistingImages => ExistingImages != null && ExistingImages.Any();
    }

}