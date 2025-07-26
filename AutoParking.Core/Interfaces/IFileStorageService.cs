namespace AutoParking.Core.Interfaces
{
    public interface IFileStorageService
    {
    Task<string> UploadFileAsync(Stream stream, string storagePath, string contentType);
    Task DeleteFileAsync(string storagePath);
    }   




}