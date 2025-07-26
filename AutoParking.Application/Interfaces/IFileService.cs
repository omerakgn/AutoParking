using AutoParking.Core.Entities;
using AutoParking.Core.Enums;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Interfaces
{
    public interface IFileService
    {  
         Task<UserDocument> UploadUserDocumentAsync(string userId, DocumentType type, IFormFile file);


    }
}