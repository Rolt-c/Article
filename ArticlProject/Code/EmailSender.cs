using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;

namespace ArticlProject.Code
{
    // Note: Microsoft discourages System.Net.Mail.SmtpClient for new work; MailKit is a drop-in alternative.
    public class EmailSender : IEmailSender
    {
        private readonly SmtpSettings settings;
        private readonly ILogger<EmailSender> logger;

        public EmailSender(IOptions<SmtpSettings> options, ILogger<EmailSender> logger)
        {
            settings = options.Value;
            this.logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Development fallback: when SMTP is not configured yet, write the message to the log
            // so the confirmation link can still be copied from the console.
            if (string.IsNullOrWhiteSpace(settings.SenderEmail) || string.IsNullOrWhiteSpace(settings.Password))
            {
                logger.LogWarning("SMTP is not configured, email to {Email} was NOT sent. Subject: {Subject}. Body: {Body}",
                    email, subject, htmlMessage);
                return;
            }

            try
            {
                using var client = new SmtpClient(settings.Host, settings.Port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(settings.SenderEmail, settings.Password)
                };

                using var message = new MailMessage
                {
                    From = new MailAddress(settings.SenderEmail, settings.SenderName, Encoding.UTF8),
                    Subject = subject,
                    SubjectEncoding = Encoding.UTF8,
                    Body = htmlMessage,
                    BodyEncoding = Encoding.UTF8,
                    IsBodyHtml = true
                };
                message.To.Add(email);

                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send email to {Email}", email);
            }
        }
    }
}
