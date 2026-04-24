using RestautAppFinal.Services.ServiceInterface;
using System.Net;
using System.Net.Mail;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class SmtpEmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _fromEmail;

        public SmtpEmailService(IConfiguration config)
        {
            _smtpServer = config["Smtp:Host"] ?? throw new ArgumentNullException("Smtp:Host manquant");
            _smtpPort = int.Parse(config["Smtp:Port"] ?? "587");
            _smtpUser = config["Smtp:Username"] ?? throw new ArgumentNullException("Smtp:Username manquant");
            _smtpPass = config["Smtp:Password"] ?? throw new ArgumentNullException("Smtp:Password manquant");
            _fromEmail = config["Smtp:FromEmail"] ?? _smtpUser;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var client = new SmtpClient(_smtpServer)
            {
                Port = _smtpPort,
                Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_fromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = false, // Change à true si tu veux du HTML
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}
