using RestautAppFinal.Services.ServiceInterface;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
          
            Console.WriteLine($"[EMAIL] To: {toEmail}\nSubject: {subject}\nBody: {body}");
            await Task.CompletedTask;
        }
    }
}
