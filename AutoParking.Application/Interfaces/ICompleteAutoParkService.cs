using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Interfaces
{
    public interface ICompleteAutoParkService
    {
        // Complete CRUD Operations - Ana amaç
        Task<string> CreateCompleteAutoParkWithToken(
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments,
            List<IFormFile> parkingLotImages,
            string token);

        Task<string> UpdateCompleteAutoPark(
            string id,
            AutoPark autoPark,
            List<Pricing> pricingList,
            List<Worker> workers,
            List<ParkingSpot> parkingSpots,
            List<IFormFile> workerDocuments,
            List<IFormFile> parkingLotImages,
            List<ExistingImageDto> existingImages,
            string token);

        Task DeleteCompleteAutoParkWithToken(string id, string token);
        
        Task<object> GetCompleteAsync(string id, HttpRequest request);

        // HTTP Request Processing - FormData işleme
        Task<string> CreateCompleteAsync(HttpRequest request);
        Task<string> UpdateCompleteAsync(string id, HttpRequest request);
        Task DeleteCompleteAsync(string id, HttpRequest request);

        // File Upload Helpers - Internal helper'lar için
        Task<FileDocument> UploadWorkerDocumentAsync(IFormFile file, string autoParkId, string workerId);
        Task<FileDocument> UploadParkingLotImageAsync(IFormFile image, string autoParkId, int imageIndex);
    }
}