using Microsoft.AspNetCore.SignalR;
using Talker.Core.Commands;
using Talker.Core.Engine;
using Talker.Core.Models;
using Talker.Core.Models.Enums;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Main.Hubs
{
    public class TalkerHub : Hub<ITalkerClient>
    {
        private readonly TalkerEngine _engine;
        private readonly SessionService _sessionService;
        private readonly LoginService _loginService;
        private readonly UserService _userService;

        public TalkerHub(
            TalkerEngine engine, 
            SessionService sessionService,
            LoginService loginService,
            UserService userService)
        {
            _engine = engine;
            _sessionService = sessionService;
            _loginService = loginService;
            _userService = userService;
        }

        public override async Task OnConnectedAsync()
        {

            var session = _sessionService.AddSession(Context.ConnectionId);

            session.State = SessionStateEnum.EnteringUsername;

            await Clients.Caller.ReceiveResponse(new EngineResponse
            {
                SenderMessage =
                @"======================================
                    Welcome to the Talker System!
                ======================================
                Please enter your username: ",
                TerminalSendType = TerminalSendTypeEnum.System
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = _sessionService.GetUser(Context.ConnectionId);

            if(user != null)
            {
                Console.WriteLine($"{user.Username} disconnected.");
                _userService.RemoveUser(user);
            }

            _sessionService.RemoveSession(Context.ConnectionId);

            await base.OnDisconnectedAsync(exception);
        }

        public async Task ProcessInput(string input)
        {
            _sessionService.UpdateActivity(Context.ConnectionId);

            var session = _sessionService.GetSession(Context.ConnectionId);

            if (session == null)
                return;

            if (session.State != SessionStateEnum.LoggedIn)
            {
                await Clients.Caller.ReceiveResponse(new EngineResponse
                {
                    SenderMessage = "Please login first.",
                    TerminalSendType = TerminalSendTypeEnum.Error
                });

                return;
            }

            var response =
                await _engine.ProcessInput(session.User!, input);
            
            await Clients.Caller.ReceiveResponse(response);

            if (response.Broadcast)
            {
                await BroadcastToRoom(
                    session.User!.CurrentRoomId,
                    response.ReceiverMessage,
                    Context.ConnectionId);
            }


        }

        public async Task LoginFailed(string reason)
        {
            await Clients.Caller.LoginFailed("Incorrect username or password");
        }

        public async Task Login(string username, string password)
        {
            var session = _sessionService.GetSession(Context.ConnectionId);

            if(session==null)
            {
                return;
            }

            var user = new User
            {
                Username = username,
                CurrentRoomId = 1,
                LoginTime = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow.AddHours(-3)
            };

            session.User = user;
            session.State = SessionStateEnum.LoggedIn;

            _userService.AddUser(user);

            var look = await _engine.ProcessInput(user, ".look");
            await Clients.Caller.ReceiveResponse(look);
            
            await Clients.Caller.LoginSuccessful();
            
            await Clients.Caller.ReceiveResponse(new EngineResponse
            {
                SenderMessage = $"Welcome {user.Username}! You were last logged in on: {user.LastActivity}",
                TerminalSendType = TerminalSendTypeEnum.System
            });            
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
