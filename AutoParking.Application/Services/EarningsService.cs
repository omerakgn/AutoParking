using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class EarningsService : IEarningsService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly string earningsCollection;

        public EarningsService(IFirebaseService firebaseService, IConfiguration configuration)
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            earningsCollection = _configuration["FbCollectionNames:EarningsCollection"] ?? "earnings";
        }

        // YAZMA — ödeme completed olduğunda gün + ay özetini günceller
        public async Task RecordEarningsAsync(string autoParkId, DateTime paymentTime, double amount, string paymentMethod)
        {
            if (amount <= 0) return; // ücretsiz / sıfır tutar yazılmaz

            // Gün/ay anahtarı TR saatine (UTC+3) göre üretilir
            var trTime = paymentTime.AddHours(3);
            var dayKey = trTime.ToString("yyyy-MM-dd");
            var monthKey = trTime.ToString("yyyy-MM");

            await UpsertSummary(autoParkId, "daily", dayKey, amount, paymentMethod);
            await UpsertSummary(autoParkId, "monthly", monthKey, amount, paymentMethod);
        }

        private async Task UpsertSummary(string autoParkId, string periodType, string periodKey, double amount, string paymentMethod)
        {
            var docId = $"{autoParkId}_{periodKey}";

            var baseFields = new Dictionary<string, object>
            {
                { "AutoParkId", autoParkId },
                { "PeriodType", periodType },
                { "PeriodKey", periodKey },
                { "UpdatedAt", DateTime.UtcNow }
            };

            var increments = new Dictionary<string, double> { { "TotalEarnings", amount } };
            switch (paymentMethod)
            {
                case "cash": increments["TotalCashEarnings"] = amount; break;
                case "card": increments["TotalCardEarnings"] = amount; break;
                case "online": increments["TotalOnlineEarnings"] = amount; break;
            }

            await _firebaseService.IncrementOrCreateFields(earningsCollection, docId, baseFields, increments);
        }

        // RAPORLAMA
        public async Task<EarningsSummary?> GetDailyAsync(string autoParkId, DateTime date)
        {
            var docId = $"{autoParkId}_{date:yyyy-MM-dd}";
            return await _firebaseService.GetDocument<EarningsSummary>(earningsCollection, docId);
        }

        public async Task<EarningsSummary?> GetMonthlyAsync(string autoParkId, int year, int month)
        {
            var docId = $"{autoParkId}_{year:D4}-{month:D2}";
            return await _firebaseService.GetDocument<EarningsSummary>(earningsCollection, docId);
        }

        public async Task<EarningsSummary> GetWeeklyAsync(string autoParkId, DateTime weekStartDate)
        {
            var result = new EarningsSummary
            {
                AutoParkId = autoParkId,
                PeriodType = "weekly",
                PeriodKey = $"{weekStartDate:yyyy-MM-dd}"
            };

            for (int i = 0; i < 7; i++)
            {
                var day = weekStartDate.Date.AddDays(i);
                var docId = $"{autoParkId}_{day:yyyy-MM-dd}";
                var daily = await _firebaseService.GetDocument<EarningsSummary>(earningsCollection, docId);
                if (daily == null) continue;

                result.TotalEarnings += daily.TotalEarnings;
                result.TotalCashEarnings += daily.TotalCashEarnings;
                result.TotalCardEarnings += daily.TotalCardEarnings;
                result.TotalOnlineEarnings += daily.TotalOnlineEarnings;
            }

            return result;
        }
    }
}