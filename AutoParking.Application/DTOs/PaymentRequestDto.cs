namespace AutoParking.Application.DTOs
{


    // Yol 1: Online ödeme — ödeyenin ID'si body'de DEĞİL, token'dan gelir
    public class PaymentRequestDto
    {
        public string AutoParkId { get; set; } = string.Empty;
        public string PlateNumber { get; set; } = string.Empty;
    }
}