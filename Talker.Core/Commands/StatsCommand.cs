using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Core.Commands
{
    public class StatsCommand : ICommandAction
    {
        private readonly UserService _userService;
        private readonly RoomService _roomService;
        private readonly SessionService _sessionService;

        public StatsCommand(
            UserService userService, 
            RoomService roomService,
            SessionService sessionService)
        {
            _userService = userService;
            _roomService = roomService;
            _sessionService = sessionService;
        }

        public string CommandName => UserCommands.Stats;

        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            var sb = new StringBuilder();
            sb.AppendLine("================ Talker Statistics ================ ");
            sb.AppendLine();
            sb.AppendLine($"Online Users : {_userService.OnlineUsers.Count()}");
            sb.AppendLine($"Sessions     : {_sessionService.Sessions.Count()}");
            sb.AppendLine($"Rooms        : {_roomService.RoomsCount()}");
            sb.AppendLine();
            sb.AppendLine("=============== Current User Stats ================ ");
            sb.AppendLine($"Username     : {user.Username}");
            sb.AppendLine($"Current Room : {user.CurrentRoomId}");
            sb.AppendLine($"Role         : {user.UserRole}");
            sb.AppendLine($"Idle         : {user.LastActivity} (not yet working)");

            return Task.FromResult(EngineResponse.Text(sb.ToString()));
        }
    }
}
