namespace OrderApp.Server.Services
{
    public class OrderService
    {
        private readonly INotificationSender _sender;

        // Places an order and sends a confirmation notification.
        // Throws ArgumentException when the email is blank.
        // Throws ArgumentNullException when the sender is null.
<<<<<<< HEAD
        // Version A
=======
        // Version B
>>>>>>> feature/b
        public OrderService(INotificationSender sender)
        {
            _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        }

        public void PlaceOrder(string customerEmail)
        {
            if (string.IsNullOrWhiteSpace(customerEmail))
                throw new ArgumentException("Customer email is required.", nameof(customerEmail));

            // ...real order processing would go here...

            _sender.Send(customerEmail, "Order placed!");
        }
    }
}
