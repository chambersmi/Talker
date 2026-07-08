using Microsoft.AspNetCore.SignalR;

namespace Talker.Hubs
{
    public class TalkerHub : Hub<ITalkerClient>
    {
        public async Task SendMessage(string user, string message)
        {
            Console.WriteLine($"{user}: {message}");
            await Clients.All.ReceiveMessage(user, message);
        }
    }
}
