using System.ComponentModel.DataAnnotations;

namespace AutoParking.Application.DTOs
{
    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Email gereklidir")]
        [EmailAddress(ErrorMessage = "Geçersiz email formatı")]
        public string Email { get; set; }
    }

    public class VerifyResetCodeRequest
    {
        [Required(ErrorMessage = "Kod gereklidir")]
        public string Code { get; set; }
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "Kod gereklidir")]
        public string Code { get; set; }
        
        [Required(ErrorMessage = "Yeni şifre gereklidir")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string NewPassword { get; set; }
    }
}