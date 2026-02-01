using Google.Cloud.Firestore;
using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.Extensions.Logging;

namespace AutoParking.Infrastructure.Services
{
    public class SimpleAuditLogService : IAuditLogService
    {
        private readonly FirestoreDb _db;
        private readonly ILogger<SimpleAuditLogService> _logger;

        public SimpleAuditLogService(FirestoreDb db, ILogger<SimpleAuditLogService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task LogAsync(string userId, string action, string collection, string docId, object? oldValue, object? newValue)
        {
            try
            {
                var now = DateTime.UtcNow;

                // 1. Ay ve Gün ID'lerini oluştur
                string monthId = now.ToString("yyyy_MM");       // Örn: 2025_12
                string dayId = now.ToString("yyyy_MM_dd");      // Örn: 2025_12_07

                // 2. Log objesini hazırla
                var logEntry = new AuditLogEntry
                {
                    UserId = userId,
                    Action = action,
                    Collection = collection,
                    DocumentId = docId,
                    OldValue = oldValue,
                    NewValue = newValue,
                    CreatedAt = Timestamp.FromDateTime(now)
                };

                // 3. Hiyerarşik yola yaz: audit_logs -> AY -> days -> GÜN -> entries -> [LOG]
                // Firestore SDK'sında bu zincirleme işlem sunucuya gitmez, sadece yolu oluşturur.
                // Sadece en sondaki .AddAsync() sunucuya gider.
                await _db.Collection("audit_logs")
                         .Document(monthId)
                         .Collection("daily_logs")
                         .Document(dayId)
                         .Collection("records")
                         .AddAsync(logEntry);
            }
            catch (Exception ex)
            {
                // Hata olursa uygulamanın çalışmasını durdurma, sadece logla.
                _logger.LogError(ex, "Audit log yazılamadı: {Action} - {DocId}", action, docId);
            }
        }
    }
}