using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{


    public class CommentService : ICommentService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;
        private readonly string commentCollection;
        public CommentService(FirestoreDb firestoreDb, IConfiguration configuration)
        {

            _firestoreDb = firestoreDb;
            _configuration = configuration;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            commentCollection = _configuration["FbCollectionNames:CommentCollection"] ?? "";

        }

        public async Task<string> CreateCommentAsync(string autoParkId, AutoParkComment comment)
        {
            try
            {
                comment.Id = Guid.NewGuid().ToString();
                comment.CreatedAt = DateTime.UtcNow;

                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(commentCollection)
                    .Document(comment.Id);

                await docRef.SetAsync(comment);

                return comment.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Alt koleksiyon olarak yorum eklenemedi: {ex.Message}");
            }
        }

        public async Task<List<AutoParkComment>> GetAllCommentsAsync(string autoParkId)
        {
            try
            {
                var collection = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(commentCollection);

                var snapshot = await collection.OrderByDescending("createdAt").GetSnapshotAsync();

                return snapshot.Documents
                    .Select(doc => doc.ConvertTo<AutoParkComment>())
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Yorumlar getirilirken hata: {ex.Message}");
            }
        }


    }


}