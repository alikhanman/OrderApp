// Moq: the mocking library used to create fake dependencies.
using Moq;
// The production code under test (OrderService, INotificationSender).
using OrderApp.Server.Services;

namespace OrderApp.Server.Tests;

/// <summary>
/// Unit tests for <see cref="OrderService"/>.
/// The real INotificationSender (EmailSender) is replaced by a Moq mock,
/// so no real email is sent and the tests run in milliseconds.
/// These are interaction-based tests: they check which calls were made.
/// </summary>
public class OrderServiceTests
{
    /// <summary>
    /// Happy path: when the email is valid, PlaceOrder must send exactly one
    /// notification, to that email address, with the message "Order placed!".
    /// </summary>
    [Fact] // A single test with no parameters.
    public void PlaceOrder_ValidEmail_SendsNotificationOnce()
    {
        // ---------- Arrange ----------

        // Create a mock (fake) implementation of INotificationSender.
        // Moq generates the fake class at runtime and records every call made to it.
        var senderMock = new Mock<INotificationSender>();

        // Create the real OrderService, injecting the fake sender.
        // .Object is the actual fake instance that implements the interface.
        var service = new OrderService(senderMock.Object);

        // ---------- Act ----------

        // Call the method under test with a valid email.
        service.PlaceOrder("ann@example.com");

        // ---------- Assert ----------

        // Verify that Send was called with exactly these arguments, exactly once.
        // The lambda is an expression tree: Moq inspects it, it does not execute it.
        // If Send was never called, called twice, or called with other values, the test fails.
        senderMock.Verify(
            s => s.Send("ann@example.com", "Order placed!"),
            Times.Once);
    }

    /// <summary>
    /// Validation: a null, empty, or whitespace-only email must cause
    /// PlaceOrder to throw an <see cref="ArgumentException"/>.
    /// The [Theory] runs this same test once per [InlineData] row (3 runs).
    /// </summary>
    /// <param name="email">The invalid email supplied by each InlineData row.</param>
    [Theory] // A parameterized test: runs once for each InlineData row.
    [InlineData("")]     // Empty string.
    [InlineData("   ")]  // Whitespace only.
    [InlineData(null)]   // Null.
    public void PlaceOrder_BlankEmail_ThrowsArgumentException(string? email)
    {
        // ---------- Arrange ----------

        // Fake sender; it is never expected to be used in this test.
        var senderMock = new Mock<INotificationSender>();

        // Real service with the fake injected.
        var service = new OrderService(senderMock.Object);

        // ---------- Act + Assert ----------

        // Assert.Throws runs the lambda inside its own try/catch.
        // The test passes only if EXACTLY ArgumentException is thrown.
        // The "!" (null-forgiving operator) silences the compiler's nullable warning,
        // since we are passing null on purpose. It has no effect at runtime.
        Assert.Throws<ArgumentException>(() => service.PlaceOrder(email!));
    }

    /// <summary>
    /// Side effect check: when the email is invalid, no notification may be sent.
    /// This guards against a bug where validation fails but the email goes out anyway.
    /// </summary>
    /// <param name="email">The invalid email supplied by each InlineData row.</param>
    [Theory] // Runs once per InlineData row.
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void PlaceOrder_BlankEmail_NeverSendsNotification(string? email)
    {
        // ---------- Arrange ----------

        // Fake sender that records any calls made to it.
        var senderMock = new Mock<INotificationSender>();

        // Real service with the fake injected.
        var service = new OrderService(senderMock.Object);

        // ---------- Act ----------

        // Call the method and swallow the expected exception.
        // We only care about what happened to the sender, not about the exception here
        // (the previous test already covers the exception).
        try { service.PlaceOrder(email!); } catch (ArgumentException) { }

        // ---------- Assert ----------

        // It.IsAny<string>() matches ANY string (including null) for each argument,
        // so Times.Never means "Send was not called at all, with any arguments".
        senderMock.Verify(
            s => s.Send(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    /// <summary>
    /// Error detail: the thrown exception must identify "customerEmail" as the
    /// offending parameter, so callers know which argument was wrong.
    /// </summary>
    [Fact]
    public void PlaceOrder_BlankEmail_ExceptionNamesTheParameter()
    {
        // Arrange: create the service with an inline fake sender.
        // The sender is not used in this test, so we do not keep a reference to the mock.
        var service = new OrderService(new Mock<INotificationSender>().Object);

        // Act: Assert.Throws returns the caught exception so we can inspect it.
        var ex = Assert.Throws<ArgumentException>(() => service.PlaceOrder(""));

        // Assert: ParamName is set by the nameof(customerEmail) argument in OrderService.
        // Expected value goes first, actual value second.
        Assert.Equal("customerEmail", ex.ParamName);
    }
}