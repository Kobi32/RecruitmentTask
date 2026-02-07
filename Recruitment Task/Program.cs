using Recruitment_Task.DI;

class Program
{
    static async Task Main(string[] args)
    {
        var(orderService,logger ) = DIServiceContainer.CreateServices();
        
        Console.WriteLine("Order Processing System");

        var tasks = new[]
        {
            orderService.ProcessOrderAsync(1),
            orderService.ProcessOrderAsync(2),
            orderService.ProcessOrderAsync(-1),
        };

        await Task.WhenAll(tasks);

        Console.WriteLine("Processing complete.");
    }
}
