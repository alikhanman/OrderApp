namespace OrderApp.Server.Services;

public class OrderLookupService
{
    private readonly IOrderRepository _repository;

    public OrderLookupService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public string GetOrderSummary(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Order id must be positive.");

        var order = _repository.GetById(id);

        if (order is null)
            throw new KeyNotFoundException($"Order {id} was not found.");

        return $"Order {order.Id} for {order.CustomerEmail}: total {order.Total:F2}";
    }
}
