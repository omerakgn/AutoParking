using AutoParking.Core.Entities;
using AutoParking.Core.Enums;
using Microsoft.AspNetCore.Http;

namespace AutoParking.Application.Interfaces
{
    public interface IFileService
    {  
         Task<FileDocument> UploadFileDocumentAsync(string userId, string type, IFormFile file);


    }
}