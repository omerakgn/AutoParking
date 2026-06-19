using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IParkingSessionService
    {
        // Giriş: kamera ya da manuel (manuelse workerId dolu)
        Task<string> CreateSessionAsync(string autoParkId, string plateNumber, string entryMethod, string? entryWorkerId = null);

        // Çıkış: süre + ücret hesaplanır, status -> unpaid
        Task<ParkingSession> RegisterExitAsync(string autoParkId, string plateNumber, string exitMethod, string? exitWorkerId = null);

        Task<ParkingSession?> GetActiveSessionAsync(string autoParkId, string plateNumber);
        Task<IEnumerable<ParkingSession>> GetSessionsAsync(string autoParkId);

        // Verilen uid bu otoparkın sahibi mi VEYA çalışanı mı?
        Task<bool> IsOwnerOrWorkerAsync(string autoParkId, string uid);

        Task<IEnumerable<ParkingSession>> GetActiveSessionsAsync(string autoParkId);
        Task<IEnumerable<ParkingSession>> GetSessionsByDateRangeAsync(string autoParkId, DateTime startUtc, DateTime endUtc);
        Task<bool> IsOwnerAsync(string autoParkId, string uid);
    }
}