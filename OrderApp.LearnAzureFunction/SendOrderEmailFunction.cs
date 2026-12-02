using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using OrderApp.LearnAzureFunction.Services;

namespace OrderApp.LearnAzureFunction;

public class SendOrderEmailFunction
{
    private readonly INotificationSender _sender;
    private readonly ILogger<SendOrderEmailFunction> _logger;

    public SendOrderEmailFunction(INotificationSender sender, ILogger<SendOrderEmailFunction> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    [Function("SendOrderEmail")]
    public async Task Run(
        [QueueTrigger("order-emails", Connection = "AzureWebJobsStorage")] string messageText,
        CancellationToken cancellationToken)
    {
        var message = JsonSerializer.Deserialize<PlaceOrderRequest>(
            messageText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (string.IsNullOrWhiteSpace(message?.Email))
            throw new InvalidOperationException("Queue message had no email.");

        await _sender.SendAsync(message.Email, "Order placed!", cancellationToken);
    }

}