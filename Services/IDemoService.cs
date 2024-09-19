using Backend.Repositories;

namespace Backend.Services
{
    public interface IDemoService
    {
        public Task<bool> SendEmailAsync(EmailRecipients emailRecipients);
    }
}
