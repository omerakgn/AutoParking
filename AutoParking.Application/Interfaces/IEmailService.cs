
namespace AutoParking.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordEmailAsync(string toEmail, string name, string password);
        Task SendWelcomeEmailAsync(string toEmail, string name, string email, string password);
        Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
        Task SendUserEmailAsync(string toEmail,string fromEmail,string FromName, string subject, string body, bool isHtml = true);
    }
}