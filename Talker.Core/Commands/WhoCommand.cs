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
    public class WhoCommand : ICommandAction
    {
        public string CommandName => UserCommands.Who;

        private readonly UserService _userService;

        public WhoCommand(UserService userService)
        {
            _userService = userService;
        }

        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            var users = _userService.OnlineUsers
                .OrderBy(u => u.Username)
                .ToList();

            var sb = new StringBuilder();

            sb.AppendLine("Users Online:");
            sb.AppendLine("-------------");

            foreach(var onlineUser in users)
            {
                sb.AppendLine($"{onlineUser.Username} {onlineUser.Description}\t{onlineUser.CurrentRoomId}");
            }

            sb.AppendLine();
            sb.AppendLine($"Total Users: {users.Count}");
            sb.AppendLine();

            return Task.FromResult(EngineResponse.Text(sb.ToString().TrimEnd()));
        }
    }
}
