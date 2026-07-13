using Microsoft.AspNetCore.SignalR;
using Talker.Core.Commands;
using Talker.Core.Engine;
using Talker.Core.Models;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Hubs
{
    public class TalkerHub : Hub<ITalkerClient>
    {
        private readonly TalkerEngine _engine;
        private readonly SessionService _sessionService;

        public TalkerHub(TalkerEngine engine, SessionService sessionService)
        {
            _engine = engine;
            _sessionService = sessionService;
        }

        public override async Task OnConnectedAsync()
        {
            var user = new User
            {
                Username = $"Guest{Random.Shared.Next(1000, 9999)}",
                CurrentRoomId = 1
            };

            _sessionService.AddSession(Context.ConnectionId, user);

            Console.WriteLine($"{user.Username} connected.");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = _sessionService.GetUser(Context.ConnectionId);

            if(user != null)
            {
                Console.WriteLine($"{user.Username} disconnected.");
            }

            _sessionService.RemoveSession(Context.ConnectionId);

            await base.OnDisconnectedAsync(exception);
        }

        public async Task ProcessInput(string input)
        {

            var user = _sessionService.GetUser(Context.ConnectionId);

            if (user == null) return;

            var result = await _engine.ProcessInput(user, input);

            await Clients.Caller.ReceiveMessage(result);
        }
    }
}
