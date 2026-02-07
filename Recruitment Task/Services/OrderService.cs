using Recruitment_Task.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recruitment_Task.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger _logger;
    public OrderService(IOrderRepository orderRepository, ILogger logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task ProcessOrderAsync(int orderId)
    {
        try
        {
            _logger.LogInfo($"Starting to process order {orderId}");

            var orderDescription = _orderRepository.GetOrder(orderId);

            // Simulate I/O-bound work
            await Task.Delay(1000);

            _logger.LogInfo($"Finished processing order {orderId}: {orderDescription}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing order {orderId}", ex);
        }
    }
}
