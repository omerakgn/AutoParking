using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class PricingService : IPricingService
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;
        private readonly string pricingCollection;

        public PricingService(FirestoreDb firestoreDb, IConfiguration configuration)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            pricingCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
        }

        public async Task<string> CreatePricing(string autoParkId, Pricing pricing)
        {
            try
            {
                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(pricingCollection)
                    .Document();

                var updates = new Dictionary<string, object>
                {
                    { "Pricing", pricing },
                };

                // MergeAll: var olan belgeyi korur, sadece pricing'i set eder
                await docRef.SetAsync(updates, SetOptions.MergeAll);

                return docRef.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Fiyatlandırma set edilirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<Pricing> GetPricingById(string autoParkId)
        {
            var docRef = _firestoreDb.Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(pricingCollection)
                    .Document();
            var snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists)
                throw new Exception("Autopark bulunamadı");

            var pricing = snapshot.ConvertTo<Pricing>();
            return pricing;
        }
        

        public async Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing)
        {
            try
            {
                var docRef = _firestoreDb.Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(pricingCollection)
                    .Document();

                pricing.UpdatedAt = DateTime.UtcNow;

                var updates = new Dictionary<string, object>
                {
                    { "Pricing", pricing },
                };

                
                await docRef.SetAsync(updates, SetOptions.MergeAll);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Fiyatlandırma set edilirken hata oluştu: {ex.Message}");
            }
        }

        public async Task<bool> DeletePricing (string autoParkId)
        {
            try
            {
                var docRef = _firestoreDb
                    .Collection(autoparkCollection)
                    .Document(autoParkId)
                    .Collection(pricingCollection)
                    .Document();

                var updates = new Dictionary<string, object>
                {
                    { "Pricing", FieldValue.Delete }
                };

                await docRef.UpdateAsync(updates);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Fiyatlandırma silinirken hata oluştu: {ex.Message}");
            }
        }


    }
}