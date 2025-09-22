using AutoParking.Core.Interfaces;
using Firebase.Storage;

namespace AutoParking.Infrastructure.Services
{
    public class FirebaseStorageService : IFileStorageService
    {
        private readonly FirebaseStorage _firebaseStorage;

        public FirebaseStorageService()
        {
            _firebaseStorage = new FirebaseStorage("beeparkapp-no11.firebasestorage.app");
        }

        public async Task<string> UploadFileAsync(Stream stream, string storagePath, string contentType)
        {
            return await _firebaseStorage
                .Child(storagePath)
                .PutAsync(stream);
        }

        public async Task DeleteFileAsync(string storagePath)
        {
            await _firebaseStorage.Child(storagePath).DeleteAsync();

        }

        public async Task GetFileAsync(string storagePath)
        {
           
        }
    }


}