using Microsoft.AspNetCore.SignalR;
using Talker.Core.Commands;
using Talker.Core.Engine;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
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

            await Clients.Caller.ReceiveResponse(response);

            if(response.Broadcast)
            {
                await BroadcastToRoom(user.CurrentRoomId, response.ReceiverMessage, Context.ConnectionId);
            }

        }

        private async Task BroadcastToRoom(int roomId, string message, string? excludeConnectionId = null)
        {
            var sessions = _sessionService.GetSessionsInRoom(roomId);

            foreach(var session in sessions)
            {
                if(session.ConnectionId == excludeConnectionId)
                {
                    continue;
                }

                //ReceiveText
                await Clients.Client(session.ConnectionId).ReceiveResponse(new EngineResponse
                {
                    SenderMessage = message
                });
            }
        }
    }
}
