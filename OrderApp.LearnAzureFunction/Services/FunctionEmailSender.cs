using Microsoft.Extensions.Logging;

namespace OrderApp.LearnAzureFunction.Services
{
    public class FunctionEmailSender : INotificationSender
    {
        private readonly ILogger<FunctionEmailSender> _logger;

        public FunctionEmailSender(ILogger<FunctionEmailSender> logger) => _logger = logger;

        public async Task SendAsync(string to, string message, CancellationToken cancellationToken)
        {
            // Stands in for a real email call
            await Task.Delay(100, cancellationToken);
            _logger.LogInformation("[EMAIL] To: {To} | Message: {Message}", to, message);
        }
    }
}
