using Microsoft.AspNetCore.Mvc;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace AutoParking.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }
       
       
        [HttpPost("send-contact")]
        public async Task<ActionResult> SendContactEmail([FromBody] SendContactEmailRequest request)
        {
            try
            {
                var subject = $"İletişim Formu - {request.FullName}";

                var body = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                            .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                            .header {{ background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%); color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                            .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
                            .field {{ background-color: white; padding: 15px; margin: 10px 0; border-left: 4px solid #1e3c72; border-radius: 0 5px 5px 0; }}
                            .label {{ font-size: 12px; color: #666; font-weight: bold; text-transform: uppercase; }}
                            .value {{ font-size: 15px; color: #333; margin-top: 4px; }}
                            .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h2>🅿️ BeforePark — Yeni İletişim Mesajı</h2>
                            </div>
                            <div class='content'>
                                <div class='field'>
                                    <div class='label'>Ad Soyad</div>
                                    <div class='value'>{request.FullName}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>E-posta</div>
                                    <div class='value'>{request.Email}</div>
                                </div>
                                {(string.IsNullOrEmpty(request.Phone) ? "" : $@"
                                <div class='field'>
                                    <div class='label'>Telefon</div>
                                    <div class='value'>{request.Phone}</div>
                                </div>")}
                                <div class='field'>
                                    <div class='label'>Mesaj</div>
                                    <div class='value'>{request.Message}</div>
                                </div>
                            </div>
                            <div class='footer'>
                                <p>Bu email BeforePark iletişim formu üzerinden gönderilmiştir.</p>
                            </div>
                        </div>
                    </body>
                    </html>";

                await _emailService.SendUserEmailAsync("info@datakritik.com", request.Email, request.FullName, subject, body, true);
                return Ok(new { message = "Mesajınız başarıyla iletildi." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Mesaj gönderilemedi: {ex.Message}");
            }
        }

        // Hesap silme talebi maili
        [HttpPost("send-delete-request")]
        public async Task<ActionResult> SendDeleteRequestEmail([FromBody] SendDeleteRequestEmailRequest request)
        {
            try
            {
                var subject = $"Hesap Silme Talebi - {request.FullName}";

                var body = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                            .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                            .header {{ background: linear-gradient(135deg, #dc2626 0%, #ef4444 100%); color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
                            .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
                            .field {{ background-color: white; padding: 15px; margin: 10px 0; border-left: 4px solid #dc2626; border-radius: 0 5px 5px 0; }}
                            .label {{ font-size: 12px; color: #666; font-weight: bold; text-transform: uppercase; }}
                            .value {{ font-size: 15px; color: #333; margin-top: 4px; }}
                            .warning {{ background-color: #fff3cd; padding: 15px; border-left: 4px solid #ffc107; margin: 20px 0; }}
                            .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h2>🗑️ Hesap Silme Talebi</h2>
                            </div>
                            <div class='content'>
                                <div class='warning'>
                                    <strong>⚠️</strong> Aşağıdaki kullanıcı hesabının silinmesini talep etmiştir.
                                </div>
                                <div class='field'>
                                    <div class='label'>Ad Soyad</div>
                                    <div class='value'>{request.FullName}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>E-posta</div>
                                    <div class='value'>{request.Email}</div>
                                </div>
                                {(string.IsNullOrEmpty(request.Reason) ? "" : $@"
                                <div class='field'>
                                    <div class='label'>Gerekçe</div>
                                    <div class='value'>{request.Reason}</div>
                                </div>")}
                            </div>
                            <div class='footer'>
                                <p>Bu email BeforePark hesap silme formu üzerinden gönderilmiştir.</p>
                            </div>
                        </div>
                    </body>
                    </html>";

                await _emailService.SendUserEmailAsync("info@datakritik.com",request.Email,request.FullName, subject, body, true);
                return Ok(new { message = "Mesajınız başarıyla iletildi." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Talep gönderilemedi: {ex.Message}");
            }
        }
    }




    public class SendContactEmailRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class SendDeleteRequestEmailRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }
}