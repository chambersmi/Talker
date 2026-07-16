using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    public class TellCommand : ICommandAction
    {
        public string CommandName => UserCommands.Tell;

        public async Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            if(request.Arguments.Count < 2)
            {
                return await Task.FromResult(
                    "Usage: .tell <user> <message>");
            }

            var targetUser = request.Arguments[0];

            //MCNOTE: check if user is logged in
            //Maybe send mail while user isn't logged in?

            var message = string.Join(" ", request.Arguments.Skip(1));

            return await Task.FromResult(
                $"Mock private message to {targetUser}: {message}");
        }
    }
}
