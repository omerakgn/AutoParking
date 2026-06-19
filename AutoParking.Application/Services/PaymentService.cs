using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly IAuditLogService _auditLogService;
        private readonly IEarningsService _earningsService;
        private readonly string autoparkCollection;
        private readonly string sessionSubCollection;

        public PaymentService(
            IFirebaseService firebaseService,
            IConfiguration configuration,
            IAuditLogService auditLogService,
            IEarningsService earningsService)
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            _auditLogService = auditLogService;
            _earningsService = earningsService;


            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            sessionSubCollection = _configuration["FbCollectionNames:SessionCollection"] ?? "sessions";
        }

        // ============================================================
        // YOL 1 — MOBİL KULLANICI ONLINE ÖDEME
        // POS başarıyla tamamlandıktan SONRA çağrılır.
        // ============================================================
        public async Task<ParkingSession> PayOnlineAsync(string autoParkId, string plateNumber, string userId)
        {
            var session = await GetUnpaidSessionAsync(autoParkId, plateNumber);

            // Ödeyen = token'dan gelen kullanıcı
            ApplyPayment(session, paidByType: "user", paidById: userId, paymentMethod: "online");

            await SaveAndIncrement(autoParkId, session, "online");

            _ = _auditLogService.LogAsync(
                userId: userId,
                action: "PayOnline",
                collection: sessionSubCollection,
                docId: session.Id!,
                oldValue: new { Status = "unpaid" },
                newValue: session);

            return session;
        }

        // ============================================================
        // YOL 2 — ÇALIŞAN/SAHİP FİZİKSEL TAHSİLAT ONAYI
        // Yetki kontrolü controller'da, bu metoda gelmeden ÖNCE yapılır.
        // ============================================================
        public async Task<ParkingSession> ConfirmCashPaymentAsync(string autoParkId, string plateNumber, string collectorUserId, string paymentMethod)
        {
            // online buradan geçemez; card değilse cash'e sabitle
            var method = paymentMethod == "card" ? "card" : "cash";

            var session = await GetUnpaidSessionAsync(autoParkId, plateNumber);

            // Tahsil eden = token'dan gelen çalışan/sahip
            ApplyPayment(session, paidByType: "worker", paidById: collectorUserId, paymentMethod: method);

            await SaveAndIncrement(autoParkId, session, method);

            _ = _auditLogService.LogAsync(
                userId: collectorUserId,
                action: "ConfirmCashPayment",
                collection: sessionSubCollection,
                docId: session.Id!,
                oldValue: new { Status = "unpaid" },
                newValue: session);

            return session;
        }

        // ============================================================
        // ORTAK YARDIMCILAR
        // ============================================================

        // Plakaya göre unpaid oturumu bulur; yoksa/değilse hata fırlatır.
        private async Task<ParkingSession> GetUnpaidSessionAsync(string autoParkId, string plateNumber)
        {
            var plate = NormalizePlate(plateNumber);

            var sessions = await _firebaseService.GetSubCollectionDocumentsByField<ParkingSession>(
                autoparkCollection, autoParkId, sessionSubCollection, "PlateNumber", plate);

            var session = sessions.FirstOrDefault(s => s.Status == "unpaid");
            if (session == null)
                throw new KeyNotFoundException($"{plate} için ödenmemiş (unpaid) oturum bulunamadı.");

            return session;
        }

        // Ödeme alanlarını oturuma işler. Tutar oturumun kendi TotalFee'sinden gelir.
        private static void ApplyPayment(ParkingSession session, string paidByType, string paidById, string paymentMethod)
        {
            session.Status = "completed";
            session.PaidByType = paidByType;
            session.PaidById = paidById;
            session.PaymentMethod = paymentMethod;
            session.PaymentTime = DateTime.UtcNow;
            session.UpdatedAt = DateTime.UtcNow;
        }

        // Oturumu kaydeder + otopark kazancını atomik artırır.
        private async Task SaveAndIncrement(string autoParkId, ParkingSession session, string paymentMethod)
        {
            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, autoParkId, sessionSubCollection, session.Id!, session);

            var amount = session.TotalFee ?? 0;
            var increments = new Dictionary<string, double> { { "Earnings.TotalEarnings", amount } };
            switch (paymentMethod)
            {
                case "cash": increments["Earnings.TotalCashEarnings"] = amount; break;
                case "card": increments["Earnings.TotalCardEarnings"] = amount; break;
                case "online": increments["Earnings.TotalOnlineEarnings"] = amount; break;
            }
            await _firebaseService.IncrementFields(autoparkCollection, autoParkId, increments);
            
            await _earningsService.RecordEarningsAsync(autoParkId, session.PaymentTime ?? DateTime.UtcNow, amount, paymentMethod);
        }

        private static string NormalizePlate(string plate) =>
            plate.Replace(" ", "").Replace("-", "").ToUpperInvariant().Trim();
    }
}