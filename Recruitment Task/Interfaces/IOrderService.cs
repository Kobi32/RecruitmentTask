namespace Recruitment_Task.Interfaces;

public interface IOrderService
{
    Task ProcessOrderAsync(int orderId);
}