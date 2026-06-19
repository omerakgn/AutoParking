using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IEarningsService
    {
        Task RecordEarningsAsync(string autoParkId, DateTime paymentTime, double amount, string paymentMethod);
        Task<EarningsSummary?> GetDailyAsync(string autoParkId, DateTime date);
        Task<EarningsSummary?> GetMonthlyAsync(string autoParkId, int year, int month);
        Task<EarningsSummary> GetWeeklyAsync(string autoParkId, DateTime weekStartDate);
    }
}