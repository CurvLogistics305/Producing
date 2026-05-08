namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting
{
    public interface IFileJacketNotificationService
    {
        Task SendFileJacketAsync(int orderId, int documentInstanceId);
    }
}
