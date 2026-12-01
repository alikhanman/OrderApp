using Moq;
// The Order model returned by the repository.
using OrderApp.Server.Models;
// The production code under test (OrderLookupService, IOrderRepository).
using OrderApp.Server.Services;

namespace OrderApp.Server.Tests;

/// <summary>
/// Unit tests for <see cref="OrderLookupService"/>.
/// The repository is replaced by a Moq stub that feeds canned data to the service.
/// These are mostly state-based tests: they assert on the result or exception,
/// not on which calls were made.
/// </summary>
public class OrderLookupServiceTests
{
    /// <summary>
    /// Happy path: when the repository has the order, GetOrderSummary returns
    /// the correctly formatted text, with the total shown to two decimal places.
    /// </summary>
    [Fact]
    public async Task GetOrderSummary_OrderExists_ReturnsFormattedSummary()
    {
        // ---------- Arrange ----------

        // Create a fake IOrderRepository.
        var repo = new Mock<IOrderRepository>();

        // Program the stub: "when GetById is called with 1, return this order".
        // The "m" suffix makes 25.5 a decimal (without it, it would be a double).
        repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Order { Id = 1, CustomerEmail = "ann@example.com", Total = 25.5m });

        // Real service with the stub repository injected.
        var service = new OrderLookupService(repo.Object);


        // ---------- Act ----------

        // Call the method under test. Internally it asks the stub for order 1.
        var summary = await service.GetOrderSummaryAsync(1);

        // ---------- Assert ----------

        // Check the RESULT (state), not the interaction.
        // 25.5 is formatted with :F2, so it appears as 25.50.
        Assert.Equal("Order 1 for ann@example.com: total 25.50", summary);
    }

    /// <summary>
    /// Not found: when the repository returns null for the id, the service
    /// must throw <see cref="KeyNotFoundException"/> with a message containing the id.
    /// </summary>
    [Fact]
    public async Task GetOrderSummary_OrderMissing_ThrowsKeyNotFound()
    {
        // Arrange: stub the repository to return null for id 42 (order not found).
        // The (Order?) cast avoids an ambiguous overload when returning a bare null.
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Order?)null);
        var service = new OrderLookupService(repo.Object);

        // Act: capture the exception thrown by the service.
        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetOrderSummaryAsync(42));

        // Assert: the message should mention the id that was not found.
        Assert.Contains("42", ex.Message);
    }

    /// <summary>
    /// Validation: ids of zero or below are invalid. The service must throw
    /// <see cref="ArgumentOutOfRangeException"/> and must NOT query the repository.
    /// </summary>
    /// <param name="id">The invalid id supplied by each InlineData row.</param>
    [Theory]
    [InlineData(0)]   // Boundary value: zero is not positive.
    [InlineData(-5)]  // A negative id.
    public async Task GetOrderSummary_NonPositiveId_ThrowsAndNeverQueriesRepository(int id)
    {
        // Arrange: no Setup needed, because the repository should never be called.
        var repo = new Mock<IOrderRepository>();
        var service = new OrderLookupService(repo.Object);

        // Act + Assert (exception): invalid ids must be rejected up front.
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetOrderSummaryAsync(id));

        // Assert (interaction): GetById must never have been called, with any id.
        // This confirms validation happens BEFORE any database work.
        repo.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    /// <summary>
    /// Failure propagation: if the repository throws (for example, the database
    /// is down), the service must let that exception reach the caller unchanged.
    /// </summary>
    [Fact]
    public async Task GetOrderSummary_RepositoryFails_ExceptionPropagates()
    {
        // Arrange: stub the repository to throw for ANY id.
        // This simulates a failure that is hard to trigger with a real database.
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .Throws(new InvalidOperationException("database is down"));
        var service = new OrderLookupService(repo.Object);

        // Act: the call should throw the same exception the stub raised.
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetOrderSummaryAsync(1));

        // Assert: the original message is preserved (nothing swallowed or rewrapped).
        Assert.Equal("database is down", ex.Message);
    }

    /// <summary>
    /// Argument matching: the stub returns a different order for each id, and
    /// the service must return the summary for the id that was requested.
    /// </summary>
    [Fact]
    public async Task GetOrderSummary_DifferentIds_ReturnDifferentOrders()
    {
        // Arrange: two separate Setups, each matching one specific id.
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Order { Id = 1, CustomerEmail = "a@x.com", Total = 1m });
        repo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Order { Id = 2, CustomerEmail = "b@x.com", Total = 2m });
        var service = new OrderLookupService(repo.Object);

        // Act + Assert: each id returns the summary of its own order.
        // Assert.Contains(expectedSubstring, actualString).
        Assert.Contains("a@x.com", await service.GetOrderSummaryAsync(1));
        Assert.Contains("b@x.com", await service.GetOrderSummaryAsync(2));
    }
}