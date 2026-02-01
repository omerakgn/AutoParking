using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IPricingService
    {
        Task<string> CreatePricing(string autoParkId, Pricing pricing, string userId);
        Task<List<Pricing>> CreateBulkPricing(string autoParkId, List<Pricing> pricingList, string userId);
        Task<Pricing> GetPricingById(string autoParkId, string pricingId);
        Task<List<Pricing>> GetAllPricingByAutoParkId(string autoParkId);
        Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing, string userId);
        Task<bool> DeletePricing(string autoParkId, string pricingId, string userId);
        Task<bool> DeleteAllPricing(string autoParkId, string userId);

   
    }
} 