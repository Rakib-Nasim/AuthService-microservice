using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AuthService.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");
        var host = smtpSettings["Host"] ?? "smtp.gmail.com";
        var port = int.Parse(smtpSettings["Port"] ?? "587");
        var enableSsl = bool.Parse(smtpSettings["EnableSsl"] ?? "true");
        var username = smtpSettings["Username"] ?? "rakibul.hasan.nasim.office@gmail.com";
        var password = smtpSettings["Password"] ?? string.Empty;
        var fromEmail = smtpSettings["FromEmail"] ?? "rakibul.hasan.nasim.office@gmail.com";

        _logger.LogInformation("SMTP: Attempting to send email to {ToEmail} from {FromEmail} using host {Host}:{Port}", toEmail, fromEmail, host, port);

        using (var client = new SmtpClient(host, port))
        {
            client.EnableSsl = enableSsl;
            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential(username, password);

            using (var mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(fromEmail);
                mailMessage.Subject = subject;
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;
                mailMessage.To.Add(toEmail);

                try
                {
                    await client.SendMailAsync(mailMessage);
                    _logger.LogInformation("SMTP: Email successfully sent to {ToEmail}", toEmail);
                }
                catch (Exception ex)
                {
                    // Log the exception but do not throw to prevent API crash in case user has not configured SMTP credentials
                    _logger.LogError(ex, "SMTP: Failed to send email to {ToEmail} due to error: {Error}", toEmail, ex.Message);
                }
            }
        }
    }
}
