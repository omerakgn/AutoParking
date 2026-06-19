namespace AutoParking.Application.DTOs
{
     // Yol 2: Çalışan/sahip tahsilatı — onaylayanın ID'si token'dan, sadece yöntem body'de
    public class CashPaymentDto
    {
        public string AutoParkId { get; set; } = string.Empty;
        public string PlateNumber { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "cash"; // "cash" | "card"
    }
}