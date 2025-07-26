using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Enums;
using AutoParking.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Services
{
    public class FileService : IFileService
    {
        
        private readonly IFileStorageService _fileStorageService;
        public FileService( IFileStorageService fileStorageService)
        {
           
            _fileStorageService = fileStorageService;
        }

        public async Task<UserDocument> UploadUserDocumentAsync(string userId, DocumentType type, IFormFile file)
        {
        

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var storagePath = $"bussines/{userId}/{uniqueFileName}";

            await using var stream = file.OpenReadStream();
            var downloadUrl = await _fileStorageService.UploadFileAsync(stream, storagePath, file.ContentType);

            var document = new UserDocument
            {
                DocumentType = type,
                FileName = uniqueFileName,
                OriginalFileName = file.FileName,
                FirebaseStoragePath = storagePath,
                DownloadUrl = downloadUrl,
                ContentType = file.ContentType,
                FileSize = file.Length,
            };

        
        return document;

            
        }
    }



}