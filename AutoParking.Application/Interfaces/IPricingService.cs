using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IPricingService
    {
        Task<string> CreatePricing(string autoParkId, Pricing pricing);
        Task<Pricing> GetPricingById(string autoParkId);
        Task<bool> UpdatePricing(string autoParkId, string pricingId, Pricing pricing);
        Task<bool> DeletePricing(string autoParkId);
   
    }
}