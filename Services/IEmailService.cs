using System.Threading.Tasks;

namespace CourierService.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody);
}
