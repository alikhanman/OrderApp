using Microsoft.EntityFrameworkCore;
using OrderApp.Server.Data;
using OrderApp.Server.Models;

namespace OrderApp.Server.Services;

public class EfOrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public EfOrderRepository(OrderDbContext db) => _db = db;

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);
        return order;
    }
}