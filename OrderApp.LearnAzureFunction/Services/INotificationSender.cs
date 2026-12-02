

namespace OrderApp.LearnAzureFunction.Services
{
    public interface INotificationSender
    {
        Task SendAsync(string to, string message, CancellationToken cancellationToken);
    }
}
