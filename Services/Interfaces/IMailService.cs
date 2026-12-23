using GymSystem_backend.MailHelpers;

namespace GymSystem_backend.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
