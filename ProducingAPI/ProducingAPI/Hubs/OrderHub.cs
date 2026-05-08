using Microsoft.AspNetCore.SignalR;

namespace ProducingAPI.Hubs
{
    public class OrderHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // ✅ Hub does NOT update DB
        public async Task RequestOrderStatusUpdate(int orderId, int newStatusId)
        {
            await Clients.All.SendAsync("OrderStatusUpdateRequested", orderId, newStatusId);
        }
    }
}
