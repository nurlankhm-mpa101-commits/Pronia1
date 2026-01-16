using System.Net;
using System.Net.Mail;

namespace Pronia.Services;

public class EmailService(IConfiguration _config) : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        using SmtpClient client = new("smtp.gmail.com", 587);
        client.Credentials = new NetworkCredential(_config["Email:Address"], _config["Email:Password"]);
        client.EnableSsl = true;

        MailMessage message = new(_config["Email:Address"], to, subject, body) { IsBodyHtml = true };
        await client.SendMailAsync(message);
    }
}