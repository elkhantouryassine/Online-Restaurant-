namespace RestautAppFinal.Services.ServiceInterface
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
