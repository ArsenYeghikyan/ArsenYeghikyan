using System.Threading.Tasks;

namespace LangTutor.Data.Notifications
{
    public interface INotificationSender
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendSmsAsync(string to, string message);
    }
}
