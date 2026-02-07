using Recruitment_Task.Interfaces;
using Recruitment_Task.Logging;
using Recruitment_Task.Repositories;
using Recruitment_Task.Services;
using Microsoft.Extensions.Configuration;

namespace Recruitment_Task.DI;

public static class DIServiceContainer
{
    public static (IOrderService, ILogger) CreateServices()
    {
        var config = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory())
             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
             .Build();

        ILogger logger = new ConsoleLogger(config);
        IOrderRepository orderRepository = new OrderRepository();
        IOrderService service = new OrderService(orderRepository, logger);

        return (service, logger);
    }
}
