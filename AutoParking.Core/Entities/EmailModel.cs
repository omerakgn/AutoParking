using System.ComponentModel.DataAnnotations;

namespace AutoParking.Core.Entities
{
      public class EmailModel
    {
        [Required(ErrorMessage = "Alıcı email adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi girin")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konu gereklidir")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj içeriği gereklidir")]
        public string Body { get; set; } = string.Empty;

        public bool IsHtml { get; set; } = true;
    }

}