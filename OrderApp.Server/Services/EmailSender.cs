namespace OrderApp.Server.Services
{
    public class EmailSender : INotificationSender
    {
        public void Send(string to, string message)
        {
            // A real version would call an SMTP server; we just print so you can see it work.
            Console.WriteLine($"[EMAIL] To: {to} | Message: {message}");
        }
    }
}
