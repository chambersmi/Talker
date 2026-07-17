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

            //var user = _sessionService.GetUser(Context.ConnectionId);

            var user = new User
            {
                Username = $"Mike{Random.Shared.Next(1000, 5000)}",
                CurrentRoomId = 1, //roomService.getstartingroom().roomid;
                LoginTime = DateTime.UtcNow
            };

            if(user != null)
            {
                var look = await _engine.ProcessInput(user, ".look");

                await Clients.Caller.ReceiveMessage(look.SenderMessage);
            }

            if (user == null) return;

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

            _sessionService.UpdateActivity(Context.ConnectionId);

            var user = _sessionService.GetUser(Context.ConnectionId);

            if (user==null)
            {
                return;
            }

            var response = await _engine.ProcessInput(user, input);

            // Send something back to the sender/user
            await Clients.Caller.ReceiveMessage(response.SenderMessage);

            // Commands stop here
            if (!response.Broadcast)
                return;

            // Broadcast only to everyone else in the room
            var sessions = _sessionService.GetSessionsInRoom(user.CurrentRoomId);

            foreach(var session in sessions)
            {
                if(session.ConnectionId == Context.ConnectionId)
                {
                    continue;
                }

                await Clients.Client(session.ConnectionId)
                    .ReceiveMessage(response.ReceiverMessage);
            }
        }
    }
}
