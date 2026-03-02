using Microsoft.AspNetCore.SignalR;

namespace TaskBoard.Services
{
    public class ChatHub : Hub
    {
        public async Task JoinGroup(string group)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, group);
        }

        public async Task LeaveGroup(string group)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
        }

        public async Task SendMessageToGroup(string group, string message)
        {
            string connectionId = Context.ConnectionId;
            await Clients.Group(group).SendAsync("ReceiveMessage", message, connectionId);
        }
    }
}
