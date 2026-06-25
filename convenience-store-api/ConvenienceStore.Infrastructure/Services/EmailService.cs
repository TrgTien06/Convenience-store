using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ConvenienceStore.Infrastructure.Services;

public interface IEmailService
{
    Task SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal totalAmount);
}

public class EmailService : IEmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _fromEmail;
    private readonly string _fromPassword;

    public EmailService(IConfiguration configuration)
    {
        _smtpHost = configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
        _smtpPort = int.Parse(configuration["Email:SmtpPort"] ?? "587");
        _fromEmail = configuration["Email:FromEmail"] ?? "";
        _fromPassword = configuration["Email:FromPassword"] ?? "";
    }

    public async Task SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal totalAmount)
    {
        if (string.IsNullOrEmpty(_fromEmail) || string.IsNullOrEmpty(_fromPassword))
        {
            Console.WriteLine( $"[Email] Skipped - SMTP not configured. Order #{orderId} for {customerName}");
            return;
        }

        try
        {
            var message = new MailMessage
            {
                From = new MailAddress(_fromEmail, "GS25 Vietnam"),
                Subject = $"GS25 - Xac nhan don hang #{orderId}",
                IsBodyHtml = true,
                Body = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <div style='background: #16a34a; color: white; padding: 20px; text-align: center;'>
                            <h1>GS25 Vietnam</h1>
                        </div>
                        <div style='padding: 30px; background: #f9fafb;'>
                            <h2>Xin chao {customerName}!</h2>
                            <p>Don hang <strong>#{orderId}</strong> da duoc tiep nhan.</p>
                            <p><strong>Tong tien:</strong> {totalAmount:N0} VND</p>
                            <p>Cam on ban da mua hang tai GS25!</p>
                        </div>
                    </div>"
            };

            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                Credentials = new NetworkCredential(_fromEmail, _fromPassword),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
            Console.WriteLine( $"[Email] Sent to {toEmail} for order #{orderId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine( $"[Email] Failed: {ex.Message}");
        }
    }
}