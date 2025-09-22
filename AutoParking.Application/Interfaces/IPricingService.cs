using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IPricingService
    {
        Task<string> CreatePricing(string autoParkId, Pricing pricing);
        Task<List<Pricing>> CreateBulkPricing(string autoParkId, List<Pricing> pricingList);
        Task<Pricing> GetPricingById(string autoParkId, string pricingId);
        Task<List<Pricing>> GetAllPricingByAutoParkId(string autoParkId);
        Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing);
        Task<bool> DeletePricing(string autoParkId, string pricingId);
        Task<bool> DeleteAllPricing(string autoParkId);

   
    }
}