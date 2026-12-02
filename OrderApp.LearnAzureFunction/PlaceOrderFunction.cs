using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace OrderApp.LearnAzureFunction;

public record PlaceOrderRequest(string? Email);

public class PlaceOrderFunction
{
    private readonly ILogger<PlaceOrderFunction> _logger;

    public PlaceOrderFunction(ILogger<PlaceOrderFunction> logger)
    {
        _logger = logger;
    }

    [Function("PlaceOrder")]
    public async Task<PlaceOrderOutput> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders")] HttpRequest req)
    {
        var request = await req.ReadFromJsonAsync<PlaceOrderRequest>();

        if (string.IsNullOrWhiteSpace(request?.Email))
        {
            return new PlaceOrderOutput
            {
                HttpResponse = new BadRequestObjectResult(new { error = "Customer email is required." })
            };
        }

        _logger.LogInformation("Queueing order for {Email}", request.Email);

        return new PlaceOrderOutput
        {
            // Output binding: this string becomes a message on the queue
            QueueMessage = JsonSerializer.Serialize(new { email = request.Email }),
            // 202 Accepted: "received, will be processed later"
            HttpResponse = new AcceptedResult()
        };
    }

    // Multi-output: one HTTP response plus one queue message
    public class PlaceOrderOutput
    {
        [QueueOutput("order-emails", Connection = "AzureWebJobsStorage")]
        public string? QueueMessage { get; set; }

        [HttpResult]
        public IActionResult HttpResponse { get; set; } = default!;
    }
}