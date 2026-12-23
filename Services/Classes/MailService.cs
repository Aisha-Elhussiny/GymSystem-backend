using GymSystem_backend.MailHelpers;
using GymSystem_backend.Services.Interfaces;
using MailKit;
using MailKit.Security;
using MailKit.Net.Smtp;
using MimeKit;
using IMailService = GymSystem_backend.Services.Interfaces.IMailService;

namespace GymSystem_backend.Services.Classes
{
    public class MailService : IMailService
    {

        public async Task SendEmailAsync(Email email)
        {

            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("Gym System ", "aishaahmedelhussiny@gmail.com"));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart ("html") { Text = email.Body };


           using var smtp = new SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("aishaahmedelhussiny@gmail.com", "yzuksximlpszqjoz");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
