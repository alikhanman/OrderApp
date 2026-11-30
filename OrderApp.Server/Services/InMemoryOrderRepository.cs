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

        public Order? GetById(int id) => _orders.TryGetValue(id, out var order) ? order : null;

        //public Order? GetById(int id)
        //{
        //    // Implementation for getting order by ID
        //    return _orders.GetValueOrDefault(id);
        //}
    }
}
