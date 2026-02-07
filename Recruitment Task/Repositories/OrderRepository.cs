using Recruitment_Task.Interfaces;
using Recruitment_Task.Models;
using System.Collections.Concurrent;

namespace Recruitment_Task.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    public OrderRepository()
    {
        _orders[1] = new Order(1, "Laptop");
        _orders[2] = new Order(2, "Phone");
    }
    public string GetOrder(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentException("OrderId must be greater than zero");

        if (!_orders.TryGetValue(orderId, out var order))
            throw new KeyNotFoundException($"Order {orderId} not found");

        return order.Description;
    } 
}
