using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces; // IAuditLogService
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class PricingService : IPricingService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly FirestoreDb _firestoreDb;
        private readonly IConfiguration _configuration;
        private readonly IAuditLogService _auditLogService; // EKLENDİ

        private readonly string autoparkCollection;
        private readonly string pricingCollection;

        public PricingService(
            FirestoreDb firestoreDb, 
            IConfiguration configuration, 
            IFirebaseService firebaseService,
            IAuditLogService auditLogService) // GÜNCELLENDİ
        {
            _firestoreDb = firestoreDb;
            _configuration = configuration;
            _firebaseService = firebaseService;
            _auditLogService = auditLogService;
            
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            pricingCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "";
        }

        // --- LOGLANACAK ---
        public async Task<string> CreatePricing(string autoParkId, Pricing pricing, string userId)
        {
            if (string.IsNullOrEmpty(pricing.Id))
                pricing.Id = Guid.NewGuid().ToString();

            pricing.CreatedAt = DateTime.UtcNow;

            var id = await _firebaseService.AddDocumentToSubCollectionWithId(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricing.Id, 
                pricing);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreatePricing",
                collection: pricingCollection,
                docId: id,
                oldValue: null,
                newValue: pricing
            );

            return id;
        }

        // --- LOGLANACAK (ÖZET) ---
        public async Task<List<Pricing>> CreateBulkPricing(string autoParkId, List<Pricing> pricingList, string userId)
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

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "CreateBulkPricing",
                collection: pricingCollection,
                docId: autoParkId,
                oldValue: null,
                newValue: new { Count = pricingList.Count }
            );

            return pricingList;
        }

        // --- LOGLANMAYACAK ---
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

        // --- LOGLANMAYACAK ---
        public async Task<List<Pricing>> GetAllPricingByAutoParkId(string autoParkId)
        {
            var pricings = await _firebaseService.GetSubCollectionDocuments<Pricing>(
                autoparkCollection, 
                autoParkId, 
                pricingCollection);

            return pricings.ToList();
        }

        // --- LOGLANACAK ---
        public async Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing, string userId)
        {
            var existing = await GetPricingById(autoParkId, pricingId);
            if (existing == null)
                throw new Exception("Güncellenecek pricing bulunamadı");

            var oldValue = new { Cost = existing.PricePerMinute, SpotType = existing.SpotType };

            pricing.Id = pricingId;
            pricing.CreatedAt = existing.CreatedAt;
            pricing.UpdatedAt = DateTime.UtcNow;

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingId, 
                pricing);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "UpdatePricing",
                collection: pricingCollection,
                docId: pricingId,
                oldValue: oldValue,
                newValue: pricing
            );

            return true;
        }

        // --- LOGLANACAK ---
        public async Task<bool> DeletePricing(string autoParkId, string pricingId, string userId)
        {
            var existing = await GetPricingById(autoParkId, pricingId);
            if (existing == null)
                throw new Exception("Silinecek pricing bulunamadı");

            await _firebaseService.DeleteSubCollectionDocument(
                autoparkCollection, 
                autoParkId, 
                pricingCollection, 
                pricingId);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeletePricing",
                collection: pricingCollection,
                docId: pricingId,
                oldValue: existing,
                newValue: null
            );

            return true;
        }

        // --- LOGLANACAK ---
        public async Task<bool> DeleteAllPricing(string autoParkId, string userId)
        {
            await _firebaseService.DeleteEntireSubCollection(
                autoparkCollection, 
                autoParkId, 
                pricingCollection);

            // LOGLAMA
            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "DeleteAllPricing",
                collection: pricingCollection,
                docId: autoParkId,
                oldValue: null,
                newValue: "All Deleted"
            );

            return true;
        }
    }
}