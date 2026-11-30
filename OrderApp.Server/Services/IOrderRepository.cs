using OrderApp.Server.Models;

namespace OrderApp.Server.Services;

public interface IOrderRepository
{
    Order? GetById(int id);
}

