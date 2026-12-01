// Moq: the mocking library used to create fake dependencies.
using Moq;
// IActionResult, OkObjectResult, BadRequestObjectResult.
using Microsoft.AspNetCore.Mvc;
// The production code under test (OrdersController, PlaceOrderRequest).
using OrderApp.Server.Controllers;
// OrderService and INotificationSender.
using OrderApp.Server.Services;
// Used to read the properties of the anonymous objects the controller returns.
using System.Text.Json;

namespace OrderApp.Server.Tests;

/// <summary>
/// Unit tests for <see cref="OrdersController"/>.
/// The controller is created by hand (no web server, no HTTP), so these tests
/// check the controller's own logic: which result type it returns for each outcome.
/// The controller depends on the concrete OrderService, so we build a REAL
/// OrderService around a MOCK INotificationSender. Only the email sending is fake.
/// </summary>
public class OrdersControllerTests
{
    /// <summary>
    /// Helper that builds the controller and its fake sender.
    /// Keeps each test short and avoids repeating the same Arrange code.
    /// Returns both so a test can verify calls on the mock if it needs to.
    /// </summary>
    private static (OrdersController Controller, Mock<INotificationSender> Sender) CreateController()
    {
        // Fake sender: records calls, sends nothing.
        var sender = new Mock<INotificationSender>();
        var sender1 = new Mock<IOrderRepository>();

        // Real service with the fake sender injected (manual constructor injection).
        var service = new OrderService(sender.Object);
        var orderlookupService = new OrderLookupService(sender1.Object);

        // Real controller with the real service injected.
        // In production the DI container does these steps for us.
        var controller = new OrdersController(service, orderlookupService);

        // Hand back the controller and the mock.
        return (controller, sender);
    }

    /// <summary>
    /// Happy path: a valid email must produce an HTTP 200 result (OkObjectResult).
    /// </summary>
    [Fact]
    public void Place_ValidEmail_ReturnsOk()
    {
        // ---------- Arrange ----------

        // Deconstruct the tuple; "_" discards the mock because this test does not need it.
        var (controller, _) = CreateController();

        // ---------- Act ----------

        // Call the action method directly, just like any other C# method.
        // No HTTP request is involved.
        var result = controller.Place(new PlaceOrderRequest("ann@example.com"));

        // ---------- Assert ----------

        // Assert.IsType passes only if the result is EXACTLY OkObjectResult.
        // OkObjectResult is what Ok(...) creates, which means HTTP 200.
        var ok = Assert.IsType<OkObjectResult>(result);

        // Also confirm the status code carried by the result.
        Assert.Equal(200, ok.StatusCode);
    }

    /// <summary>
    /// Response body: the 200 response must contain the message and the email.
    /// The controller returns an anonymous object, so we convert it to JSON
    /// to read its properties safely.
    /// </summary>
    [Fact]
    public void Place_ValidEmail_BodyContainsMessageAndEmail()
    {
        // Arrange: build the controller; the mock is not needed here.
        var (controller, _) = CreateController();

        // Act: place a valid order.
        var result = controller.Place(new PlaceOrderRequest("ann@example.com"));

        // Assert: first confirm it is an Ok result so we can read its Value.
        var ok = Assert.IsType<OkObjectResult>(result);

        // Convert the anonymous body object to a JsonElement.
        // (Reading anonymous-type properties directly across projects is awkward,
        // so serializing is the simplest reliable approach.)
        var body = JsonSerializer.SerializeToElement(ok.Value);

        // Property names are exactly as written in the controller: "message" and "Email".
        // (The real API output is camel-cased to "email" by ASP.NET Core's serializer;
        // plain JsonSerializer here does not apply that rule.)
        Assert.Equal("Order placed", body.GetProperty("message").GetString());
        Assert.Equal("ann@example.com", body.GetProperty("Email").GetString());
    }

    /// <summary>
    /// Pass-through check: the controller must actually cause the notification
    /// to be sent once, with the right arguments, via OrderService.
    /// </summary>
    [Fact]
    public void Place_ValidEmail_SendsNotificationOnce()
    {
        // Arrange: this time keep the mock so we can verify calls on it.
        var (controller, sender) = CreateController();

        // Act: place a valid order.
        controller.Place(new PlaceOrderRequest("ann@example.com"));

        // Assert: the fake sender saw exactly one matching call.
        sender.Verify(
            s => s.Send("ann@example.com", "Order placed!"),
            Times.Once);
    }

    /// <summary>
    /// Validation failure: a null, empty, or whitespace email must produce
    /// an HTTP 400 result (BadRequestObjectResult), not an exception.
    /// The [Theory] runs once per [InlineData] row (3 runs).
    /// </summary>
    /// <param name="email">The invalid email supplied by each InlineData row.</param>
    [Theory] // Runs once for each InlineData row.
    [InlineData("")]     // Empty string.
    [InlineData("   ")]  // Whitespace only.
    [InlineData(null)]   // Null.
    public void Place_BlankEmail_ReturnsBadRequest(string? email)
    {
        // Arrange: build the controller; the mock is not needed here.
        var (controller, _) = CreateController();

        // Act: the "!" silences the nullable warning; we pass null on purpose.
        // OrderService throws ArgumentException, and the controller's catch block
        // converts it into a BadRequest result instead of letting it escape.
        var result = controller.Place(new PlaceOrderRequest(email!));

        // Assert: the result must be BadRequestObjectResult (HTTP 400).
        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, bad.StatusCode);
    }

    /// <summary>
    /// Error body: the 400 response must carry the validation message
    /// from OrderService so the client knows what went wrong.
    /// </summary>
    [Fact]
    public void Place_BlankEmail_BodyContainsErrorMessage()
    {
        // Arrange: build the controller; the mock is not needed here.
        var (controller, _) = CreateController();

        // Act: submit an empty email.
        var result = controller.Place(new PlaceOrderRequest(""));

        // Assert: confirm it is a BadRequest so we can read its Value.
        var bad = Assert.IsType<BadRequestObjectResult>(result);

        // Convert the anonymous body object to JSON to read the "error" property.
        var body = JsonSerializer.SerializeToElement(bad.Value);

        // The exact message includes ASP.NET's "(Parameter 'customerEmail')" suffix,
        // so check for the key phrase instead of the whole string.
        Assert.Contains("Customer email is required", body.GetProperty("error").GetString());
    }

    /// <summary>
    /// Side effect check: when the request is rejected with a 400,
    /// no notification may have been sent.
    /// </summary>
    [Fact]
    public void Place_BlankEmail_NeverSendsNotification()
    {
        // Arrange: keep the mock so we can verify calls on it.
        var (controller, sender) = CreateController();

        // Act: submit an empty email; the controller returns BadRequest.
        controller.Place(new PlaceOrderRequest(""));

        // Assert: Send was not called at all, with any arguments.
        sender.Verify(
            s => s.Send(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    /// <summary>
    /// Scope of the catch block: the controller only catches ArgumentException.
    /// Any other failure (for example the email server being down) must propagate,
    /// not be disguised as a 400. In a real app, global exception handling would
    /// turn it into a 500.
    /// </summary>
    [Fact]
    public void Place_SenderThrowsUnexpectedException_Propagates()
    {
        // Arrange: build the controller and keep the mock.
        var (controller, sender) = CreateController();

        // Program the stub: Send throws for ANY arguments.
        sender.Setup(s => s.Send(It.IsAny<string>(), It.IsAny<string>()))
              .Throws(new InvalidOperationException("smtp server is down"));

        // Act + Assert: InvalidOperationException is not an ArgumentException,
        // so the controller's catch block ignores it and it escapes the action.
        var ex = Assert.Throws<InvalidOperationException>(
            () => controller.Place(new PlaceOrderRequest("ann@example.com")));

        // Assert: the original message is preserved.
        Assert.Equal("smtp server is down", ex.Message);
    }
}