using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace WPF_SERVER.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            // Gửi tin nhắn đến tất cả client đang kết nối
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
