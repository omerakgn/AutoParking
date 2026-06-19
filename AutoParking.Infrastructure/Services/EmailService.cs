using System.Net;
using System.Net.Mail;
using AutoParking.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AutoParking.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            _smtpHost = _configuration["SmtpSettings:Host"];
            _smtpPort = int.Parse(_configuration["SmtpSettings:Port"]);
            _smtpUsername = _configuration["SmtpSettings:Username"];
            _smtpPassword = _configuration["SmtpSettings:Password"];
            _fromEmail = _configuration["SmtpSettings:FromEmail"];
            _fromName = _configuration["SmtpSettings:FromName"];
        }

        // ✅ GENEL EMAIL GÖNDERME
        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                Console.WriteLine($"📧 Email gönderiliyor: {toEmail}");
                Console.WriteLine($"   Konu: {subject}");

                using (var client = new SmtpClient(_smtpHost, _smtpPort))
                {
                    client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);
                    client.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_fromEmail, _fromName),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = isHtml
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);

                    Console.WriteLine($"✅ Email başarıyla gönderildi: {toEmail}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Email gönderme hatası: {ex.Message}");
                throw new Exception($"Email gönderme hatası: {ex.Message}", ex);
            }
        }

        // ✅ KULLANICI İÇİN EMAIL GÖNDERME
        public async Task SendUserEmailAsync(string toEmail,string fromEmail,string fromName, string subject, string body, bool isHtml = true)
        {
            try
            {
                Console.WriteLine($"📧 Email gönderiliyor: {toEmail}");
                Console.WriteLine($"   Konu: {subject}");

                using (var client = new SmtpClient(_smtpHost, _smtpPort))
                {
                    client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);
                    client.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail, fromName),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = isHtml
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);

                    Console.WriteLine($"✅ Email başarıyla gönderildi: {toEmail}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Email gönderme hatası: {ex.Message}");
                throw new Exception($"Email gönderme hatası: {ex.Message}", ex);
            }
        }
        // ✅ ŞİFRE EMAIL'İ GÖNDER
        // EmailService.cs - SendPasswordEmailAsync metodu

        public async Task SendPasswordEmailAsync(string toEmail, string name, string password)
        {
            var subject = "BeePark - Giriş Bilgileriniz";
            
            var body = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                .header {{ 
                    background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                    color: white; padding: 20px; text-align: center; 
                    border-radius: 5px 5px 0 0; 
                }}
                .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
                .credentials {{ 
                    background-color: white; 
                    padding: 20px; 
                    margin: 20px 0; 
                    border-left: 4px solid #1e3c72; 
                }}
                .password {{ 
                    font-size: 24px; 
                    font-weight: bold; 
                    color: #1e3c72; 
                    letter-spacing: 2px; 
                }}
                .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
                .warning {{ 
                    background-color: #fff3cd; 
                    padding: 15px; 
                    border-left: 4px solid #ffc107; 
                    margin: 20px 0; 
                }}
                .button {{
                    display: inline-block;
                    background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                    color: white;
                    padding: 15px 30px;
                    text-decoration: none;
                    border-radius: 5px;
                    font-weight: bold;
                }}
            </style>
        </head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>🅿️ BeePark</h1>
                </div>
                <div class='content'>
                    <h2>Merhaba {name},</h2>
                    <p>BeePark sistemine hoş geldiniz! Personel hesabınız başarıyla oluşturulmuştur.</p>
                    
                    <div class='credentials'>
                        <p><strong>📧 Email:</strong> {toEmail}</p>
                        <p><strong>🔑 Şifre:</strong></p>
                        <p class='password'>{password}</p>
                    </div>

                    <div class='warning'>
                        <strong>⚠️ Güvenlik Uyarısı:</strong>
                        <p>İlk girişinizde şifrenizi değiştirmenizi öneririz.</p>
                    </div>

                    <p>Sisteme giriş yapmak için aşağıdaki bilgileri kullanabilirsiniz:</p>
                    <p style='text-align: center; margin: 30px 0;'>
                        <a href='https://yourapp.com/login' class='button'>
                            Giriş Yap
                        </a>
                    </p>
                </div>
                <div class='footer'>
                    <p>Bu email otomatik olarak gönderilmiştir.</p>
                    <p>&copy; 2025 BeePark. Tüm hakları saklıdır.</p>
                </div>
            </div>
        </body>
        </html>";

            await SendEmailAsync(toEmail, subject, body, true);
        }

        // ✅ HOŞ GELDİN EMAIL'İ (Detaylı)
       // EmailService.cs - SendWelcomeEmailAsync metodu

        public async Task SendWelcomeEmailAsync(string toEmail, string name, string email, string password)
        {
            var subject = "BeePark'a Hoş Geldiniz! 🎉";
            
            var body = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                .header {{ 
                    background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                    color: white; padding: 30px; text-align: center; 
                    border-radius: 10px 10px 0 0; 
                }}
                .content {{ background-color: #ffffff; padding: 40px; }}
                .credentials-box {{ 
                    background-color: #f8f9fa; 
                    padding: 25px; 
                    margin: 25px 0; 
                    border-radius: 8px;
                    border: 2px solid #1e3c72;
                }}
                .credential-item {{ 
                    margin: 15px 0; 
                    padding: 12px;
                    background-color: white;
                    border-radius: 5px;
                }}
                .label {{ color: #666; font-size: 14px; font-weight: bold; }}
                .value {{ 
                    font-size: 18px; 
                    color: #333; 
                    font-family: 'Courier New', monospace;
                    margin-top: 5px;
                }}
                .password-value {{ 
                    font-size: 24px; 
                    font-weight: bold; 
                    color: #1e3c72; 
                    letter-spacing: 3px;
                }}
                .button {{ 
                    display: inline-block;
                    background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                    color: white; 
                    padding: 15px 40px; 
                    text-decoration: none; 
                    border-radius: 25px; 
                    font-weight: bold;
                    margin: 20px 0;
                }}
                .tips {{ 
                    background-color: #e3f2fd; 
                    padding: 20px; 
                    border-left: 4px solid #1976d2; 
                    margin: 20px 0; 
                }}
                .warning {{ 
                    background-color: #fff3cd; 
                    padding: 20px; 
                    border-left: 4px solid #ffc107; 
                    margin: 20px 0; 
                }}
                .footer {{ 
                    text-align: center; 
                    margin-top: 30px; 
                    padding-top: 20px;
                    border-top: 1px solid #eee;
                    color: #666; 
                    font-size: 12px; 
                }}
                .link {{ color: #1e3c72; text-decoration: none; }}
            </style>
        </head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1 style='margin: 0; font-size: 32px;'>🅿️ BeePark</h1>
                    <p style='margin: 10px 0 0 0; font-size: 18px;'>Personel Yönetim Sistemi</p>
                </div>
                
                <div class='content'>
                    <h2>Merhaba {name}! 👋</h2>
                    <p>BeePark personel yönetim sistemine <strong>hoş geldiniz!</strong></p>
                    <p>Hesabınız başarıyla oluşturulmuştur ve artık sisteme erişebilirsiniz.</p>

                    <div class='credentials-box'>
                        <h3 style='margin-top: 0; color: #1e3c72;'>🔐 Giriş Bilgileriniz</h3>
                        
                        <div class='credential-item'>
                            <div class='label'>📧 EMAIL ADRESİ</div>
                            <div class='value'>{email}</div>
                        </div>

                        <div class='credential-item'>
                            <div class='label'>🔑 ŞİFRE</div>
                            <div class='password-value'>{password}</div>
                        </div>
                    </div>

                    <div style='text-align: center;'>
                        <a href='https://yourapp.com/login' class='button'>
                            🚀 Sisteme Giriş Yap
                        </a>
                    </div>

                    <div class='tips'>
                        <strong>💡 İpuçları:</strong>
                        <ul style='margin: 10px 0;'>
                            <li>Şifrenizi kimseyle paylaşmayın</li>
                            <li>İlk girişte şifrenizi değiştirmenizi öneririz</li>
                            <li>Bu email'i güvenli bir yerde saklayın</li>
                        </ul>
                    </div>

                    <div class='warning'>
                        <strong>⚠️ Güvenlik Uyarısı</strong>
                        <p style='margin: 10px 0;'>
                            Bu email size özel giriş bilgilerinizi içermektedir. 
                            Lütfen kimseyle paylaşmayın ve güvenli bir şekilde saklayın.
                        </p>
                    </div>

                    <p>Herhangi bir sorunuz varsa, lütfen yöneticinizle iletişime geçin.</p>
                    
                    <p style='margin-top: 30px;'>
                        <strong>İyi çalışmalar dileriz! 🎯</strong><br>
                        BeePark Ekibi
                    </p>
                </div>

                <div class='footer'>
                    <p>Bu email otomatik olarak gönderilmiştir. Lütfen yanıtlamayın.</p>
                    <p style='margin-top: 10px;'>
                        <a href='https://yourapp.com' class='link'>BeePark</a> | 
                        <a href='https://yourapp.com/privacy' class='link'>Gizlilik</a> | 
                        <a href='https://yourapp.com/support' class='link'>Destek</a>
                    </p>
                    <p style='margin-top: 10px;'>&copy; 2025 BeePark. Tüm hakları saklıdır.</p>
                </div>
            </div>
        </body>
        </html>";

            await SendEmailAsync(toEmail, subject, body, true);
        }
    }
}