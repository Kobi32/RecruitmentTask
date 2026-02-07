using Moq;
using Recruitment_Task.Interfaces;
using Recruitment_Task.Logging;
using Recruitment_Task.Models;
using Recruitment_Task.Services;
using Xunit;

namespace Recruitment_Task.Tests.Service;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _mockRepository;
    private readonly Mock<ILogger> _mockLogger;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _mockRepository = new Mock<IOrderRepository>();
        _mockLogger = new Mock<ILogger>();
        _orderService = new OrderService(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact(DisplayName = "Given Valid OrderId When Processing Order Then Processes Successfully")]
    public async Task GivenValidOrderId_WhenProcessingOrder_ThenProcessesSuccessfully()
    {
        int orderId = 1;
        var order = new Order(orderId, "Test Order");
        _mockRepository.Setup(r => r.GetOrder(orderId)).Returns(order.Description);

        await _orderService.ProcessOrderAsync(orderId);

        _mockRepository.Verify(r => r.GetOrder(orderId), Times.Once);
        _mockLogger.Verify(l => l.LogInfo(It.Is<string>(s => s.Contains($"Starting to process order {orderId}"))), Times.Once);
        _mockLogger.Verify(l => l.LogInfo(It.Is<string>(s => s.Contains($"Finished processing order {orderId}"))), Times.Once);
    }

    [Fact(DisplayName = "Given Negative OrderId When Processing Order Then Logs ArgumentException Error")]
    public async Task GivenNegativeOrderId_WhenProcessingOrder_ThenLogsArgumentExceptionError()
    {
        int invalidId = -1;
        _mockRepository.Setup(r => r.GetOrder(invalidId)).Throws<ArgumentException>();

        await _orderService.ProcessOrderAsync(invalidId);

        _mockRepository.Verify(r => r.GetOrder(invalidId), Times.Once);
        _mockLogger.Verify(
            l => l.LogError(
                It.Is<string>(s => s.Contains($"Error processing order {invalidId}")),
                It.Is<Exception>(e => e is ArgumentException)
            ),
            Times.Once
        );
    }

    [Fact(DisplayName = "Given Non-existent OrderId When Processing Order Then Logs KeyNotFound Error")]
    public async Task GivenNonexistentOrderId_WhenProcessingOrder_ThenLogsKeyNotFoundError()
    {
        int nonexistentId = 999;
        _mockRepository.Setup(r => r.GetOrder(nonexistentId)).Throws(new KeyNotFoundException());

        await _orderService.ProcessOrderAsync(nonexistentId);

        _mockRepository.Verify(r => r.GetOrder(nonexistentId), Times.Once);
        _mockLogger.Verify(
            l => l.LogError(
                It.Is<string>(s => s.Contains($"Error processing order {nonexistentId}")),
                It.Is<Exception>(e => e is KeyNotFoundException)
            ),
            Times.Once
        );
    }
}
