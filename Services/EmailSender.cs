using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BookstoreApp.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Fake email sender - logs to console
            Console.WriteLine($"Sending email to {email} with subject {subject}");
            return Task.CompletedTask;
        }
    }
}
