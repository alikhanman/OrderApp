namespace OrderApp.Server.Services
{
    public interface INotificationSender
    {
        void Send(string to, string message);
    }
}
