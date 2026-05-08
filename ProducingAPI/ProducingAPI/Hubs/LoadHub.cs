using Microsoft.AspNetCore.SignalR;

namespace ProducingAPI.Hubs
{
    public class LoadHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Other methods for managing loads
    }
}
