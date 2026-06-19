using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{
    public interface IPaymentService
    {
        // Yol 1: Mobil kullanıcı online ödeme (POS başarısından SONRA çağrılır)
        Task<ParkingSession> PayOnlineAsync(string autoParkId, string plateNumber, string userId);

        // Yol 2: Çalışan/sahip fiziksel tahsilat onayı
        Task<ParkingSession> ConfirmCashPaymentAsync(string autoParkId, string plateNumber, string collectorUserId, string paymentMethod);
    }
}