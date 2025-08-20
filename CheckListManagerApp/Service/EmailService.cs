using Microsoft.Extensions.Options;
using CheckListManagerApp.Models;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;


namespace CheckListManagerApp.Service
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public Task SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            var emailToSend = new MimeMessage();
            emailToSend.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            emailToSend.To.Add(MailboxAddress.Parse(toEmail));
            emailToSend.Subject = subject;
            emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlContent };

            //Sending the actual email
            using (var emailClient = new SmtpClient())
            {
                emailClient.Connect("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);
                emailClient.Authenticate(_settings.Username, _settings.Password);
                emailClient.Send(emailToSend);
                emailClient.Disconnect(true);
            }

            return Task.CompletedTask;
        }
    }
}
