// Service/IEmailService.cs
namespace HospitalManagement.Service {
    public interface IEmailService {
        Task SendEmailAsync(string toEmail, string subject, string htmlBody);
        }
    }