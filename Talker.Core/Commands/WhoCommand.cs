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
            var getAllUsers = _userService.GetAllUsersLoggedOn();

            var sb = new StringBuilder();

            sb.AppendLine("Users Online:");
            sb.AppendLine("-------------");

            foreach(var users in getAllUsers)
            {
                sb.AppendLine(users);
            }

            sb.AppendLine();
            sb.AppendLine($"Total Users: {getAllUsers.Count}");
            sb.AppendLine();

            return Task.FromResult(EngineResponse.Text(sb.ToString().TrimEnd()));
        }
    }
}
