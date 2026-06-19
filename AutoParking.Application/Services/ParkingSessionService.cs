using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Application.Services
{
    public class ParkingSessionService : IParkingSessionService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly IAuditLogService _auditLogService;

        private readonly string autoparkCollection;
        private readonly string pricingSubCollection;
        private readonly string sessionSubCollection;
        private readonly string workersCollection;

        public ParkingSessionService(
            IFirebaseService firebaseService,
            IConfiguration configuration,
            IAuditLogService auditLogService)
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            _auditLogService = auditLogService;

            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
            pricingSubCollection = _configuration["FbCollectionNames:PricingCollection"] ?? "pricing";
            sessionSubCollection = _configuration["FbCollectionNames:SessionCollection"] ?? "sessions";
            workersCollection = _configuration["FbCollectionNames:WorkerCollection"] ?? "workers";
        }

        // --- GİRİŞ (Create) ---
        public async Task<string> CreateSessionAsync(string autoParkId, string plateNumber, string entryMethod, string? entryWorkerId = null)
        {
            var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, autoParkId);
            if (autoPark == null)
                throw new KeyNotFoundException($"AutoPark {autoParkId} bulunamadı");

            var plate = NormalizePlate(plateNumber);

            // Aynı plaka zaten içerideyse tekrar giriş engellenir
            var existingActive = await GetActiveSessionAsync(autoParkId, plate);
            if (existingActive != null)
                throw new InvalidOperationException($"{plate} plakalı araç zaten otoparkta aktif.");

            // Boş yer rezerve et (transaction). Dolu ise giriş engellenir.
            var spotReserved = await _firebaseService.TryDecrementAvailableSpotsAsync(autoparkCollection, autoParkId);
            if (!spotReserved)
                throw new InvalidOperationException("Otopark dolu, araç girişi yapılamaz.");

            var session = new ParkingSession
            {
                PlateNumber = plate,
                AutoParkId = autoParkId,
                SpotType = "Standard",
                Status = "active",
                EntryTime = DateTime.UtcNow,
                EntryMethod = entryMethod,
                EntryWorkerId = entryMethod == "manual" ? entryWorkerId : null,
                CreatedAt = DateTime.UtcNow
            };

            var sessionId = await _firebaseService.AddDocumentToSubCollection(
                autoparkCollection, autoParkId, sessionSubCollection, session);

            _ = _auditLogService.LogAsync(
                userId: entryWorkerId ?? $"{autoParkId}-camera",
                action: "CreateSession",
                collection: sessionSubCollection,
                docId: sessionId,
                oldValue: null,
                newValue: session);

            return sessionId;
        }

        // --- ÇIKIŞ (Exit + Ücret) ---
        public async Task<ParkingSession> RegisterExitAsync(string autoParkId, string plateNumber, string exitMethod, string? exitWorkerId = null)
        {
            var plate = NormalizePlate(plateNumber);
            var session = await GetActiveSessionAsync(autoParkId, plate);
            if (session == null)
                throw new KeyNotFoundException($"{plate} için aktif oturum bulunamadı.");

            var oldValue = new { session.Status, session.ExitTime, session.TotalFee };

            var exitTime = DateTime.UtcNow;

            // Süre: yukarı yuvarla (ceil), minimum 1 dk
            var duration = (int)Math.Ceiling((exitTime - session.EntryTime).TotalMinutes);
            if (duration < 1) duration = 1;

            // Pricing snapshot (SpotType ile eşleşen döküman)
            var pricingList = await _firebaseService.GetSubCollectionDocumentsByField<Pricing>(
                autoparkCollection, autoParkId, pricingSubCollection, "SpotType", session.SpotType);
            var pricing = pricingList.FirstOrDefault();
            if (pricing == null)
                throw new InvalidOperationException($"'{session.SpotType}' için fiyatlandırma bulunamadı.");

            session.ExitTime = exitTime;
            session.ExitMethod = exitMethod;
            session.ExitWorkerId = exitMethod == "manual" ? exitWorkerId : null;
            session.DurationMinutes = duration;
            session.PricePerMinute = pricing.PricePerMinute;
            session.TotalFee = Math.Round(duration * pricing.PricePerMinute, 2);

            // Ücretsiz otopark / fiyat 0 ise ödeme gerekmez, direkt completed
            if (session.TotalFee <= 0)
            {
                session.Status = "completed";
                session.PaymentMethod = "free";
                session.PaymentTime = DateTime.UtcNow;
            }
            else
            {
                session.Status = "unpaid";
            }

            session.UpdatedAt = DateTime.UtcNow;

            await _firebaseService.UpdateSubCollectionDocument(
                autoparkCollection, autoParkId, sessionSubCollection, session.Id!, session);

            // Çıkışta boş yeri serbest bırak (transaction, TotalSpots'u aşmaz)
            await _firebaseService.IncrementAvailableSpotsAsync(autoparkCollection, autoParkId);

            _ = _auditLogService.LogAsync(
                userId: exitWorkerId ?? $"{autoParkId}-camera",
                action: "RegisterExit",
                collection: sessionSubCollection,
                docId: session.Id!,
                oldValue: oldValue,
                newValue: session);

            return session;
        }

        // --- Yardımcı Read'ler ---
        public async Task<ParkingSession?> GetActiveSessionAsync(string autoParkId, string plateNumber)
        {
            var plate = NormalizePlate(plateNumber);
            var sessions = await _firebaseService.GetSubCollectionDocumentsByField<ParkingSession>(
                autoparkCollection, autoParkId, sessionSubCollection, "PlateNumber", plate);
            return sessions.FirstOrDefault(s => s.Status == "active");
        }

        public async Task<IEnumerable<ParkingSession>> GetSessionsAsync(string autoParkId)
        {
            return await _firebaseService.GetSubCollectionDocuments<ParkingSession>(
                autoparkCollection, autoParkId, sessionSubCollection);
        }

        // --- YETKİ KONTROLÜ ---
        // Verilen uid, bu otoparkın sahibi mi VEYA bu otoparkta çalışan mı?
        public async Task<bool> IsOwnerOrWorkerAsync(string autoParkId, string uid)
        {
            var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, autoParkId);
            if (autoPark == null)
                return false;

            // Sahip mi?
            if (autoPark.Info.OwnerId == uid)
                return true;

            // Çalışan mı? (Worker.Id = Firebase uid)
            var worker = await _firebaseService.GetDocument<Worker>(workersCollection, uid);
            if (worker != null && worker.AutoParkId == autoParkId)
                return true;

            return false;
        }

        private static string NormalizePlate(string plate) =>
            plate.Replace(" ", "").Replace("-", "").ToUpperInvariant().Trim();

        
        // Otoparkta şu an aktif olan tüm araçlar
        public async Task<IEnumerable<ParkingSession>> GetActiveSessionsAsync(string autoParkId)
        {
            return await _firebaseService.GetSubCollectionDocumentsByField<ParkingSession>(
                autoparkCollection, autoParkId, sessionSubCollection, "Status", "active");
        }

        // Verilen UTC aralığında girişi VEYA çıkışı olan oturumlar (backend filtreleme)
        public async Task<IEnumerable<ParkingSession>> GetSessionsByDateRangeAsync(string autoParkId, DateTime startUtc, DateTime endUtc)
        {
            var all = await _firebaseService.GetSubCollectionDocuments<ParkingSession>(
                autoparkCollection, autoParkId, sessionSubCollection);

            return all.Where(s =>
                (s.EntryTime >= startUtc && s.EntryTime < endUtc) ||
                (s.ExitTime.HasValue && s.ExitTime.Value >= startUtc && s.ExitTime.Value < endUtc)
            );
        }

        // Sadece otopark sahibi mi?
        public async Task<bool> IsOwnerAsync(string autoParkId, string uid)
        {
            var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, autoParkId);
            return autoPark != null && autoPark.Info.OwnerId == uid;
        }
    }
}