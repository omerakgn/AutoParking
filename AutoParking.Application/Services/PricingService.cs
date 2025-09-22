using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class PricingService : IPricingService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;
        private readonly string pricingCollection;

        public PricingService(FirestoreDb firestoreDb, IConfiguration configuration, IFirebaseService firebaseService)
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            pricingCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
        }

       public async Task<string> CreatePricing(string autoParkId, Pricing pricing)
        {
            if (string.IsNullOrEmpty(pricing.Id))
                pricing.Id = Guid.NewGuid().ToString();

            pricing.CreatedAt = DateTime.UtcNow;

            return await _firebaseService.AddDocumentToSubCollectionWithId(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricing.Id, 
                pricing);
        }

        public async Task<List<Pricing>> CreateBulkPricing(string autoParkId, List<Pricing> pricingList)
        {
            foreach (var pricing in pricingList)
            {
                if (string.IsNullOrEmpty(pricing.Id))
                    pricing.Id = Guid.NewGuid().ToString();

                pricing.CreatedAt = DateTime.UtcNow;
            }

            var pricingDict = pricingList.ToDictionary(p => p.Id, p => p);
            await _firebaseService.BatchUpdateSubCollectionDocuments(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingDict);

            return pricingList;
        }

        public async Task<Pricing> GetPricingById(string autoParkId, string pricingId)
        {
            var pricing = await _firebaseService.GetSubCollectionDocument<Pricing>(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingId);

            if (pricing == null)
                throw new Exception("Pricing bulunamadı");

            return pricing;
        }

        public async Task<List<Pricing>> GetAllPricingByAutoParkId(string autoParkId)
        {
            var pricings = await _firebaseService.GetSubCollectionDocuments<Pricing>(
                autoparkCollection, 
                autoParkId, 
                pricingCollection);

            return pricings.ToList();
        }

        public async Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing)
        {
            var existing = await GetPricingById(autoParkId, pricingId);
            if (existing == null)
                throw new Exception("Güncellenecek pricing bulunamadı");

            pricing.Id = pricingId;
            pricing.CreatedAt = existing.CreatedAt;
            pricing.UpdatedAt = DateTime.UtcNow;

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingId, 
                pricing);

            return true;
        }

        public async Task<bool> DeletePricing(string autoParkId, string pricingId)
        {
            var existing = await GetPricingById(autoParkId, pricingId);
            if (existing == null)
                throw new Exception("Silinecek pricing bulunamadı");

            await _firebaseService.DeleteSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingId);

            return true;
        }

        public async Task<bool> DeleteAllPricing(string autoParkId)
        {
            await _firebaseService.DeleteEntireSubCollection(
                autoparkCollection, 
                autoParkId, 
                pricingCollection);
            return true;
        }


    }
}