using OrderApp.Server.Models;
namespace OrderApp.Server.Services
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<int, Order> _orders = new()
        {
            [1] = new Order { Id = 1, CustomerEmail = "ann@example.com", Total = 25.50m },
            [2] = new Order { Id = 2, CustomerEmail = "bob@example.com", Total = 99.99m },
        };

        public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => _orders.TryGetValue(id, out var order) ? order : null;

        public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
        {
            var newId = _orders.Keys.Max() + 1;
            order.Id = newId;
            _orders[newId] = order;
            return order;
        }
    }
}
