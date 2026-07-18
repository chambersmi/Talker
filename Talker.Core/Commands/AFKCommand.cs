using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    public class AFKCommand : ICommandAction
    {
        public string CommandName => UserCommands.AFK;

        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            if (request.Arguments.Count == 0)
            {
                user.AFKMessage = "- AFK";

                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = $"You have gone AFK. Press enter to return."
                });
            }

            var afkMessage = string.Join(" ", request.Arguments);

            user.AFKMessage = afkMessage;

            return Task.FromResult(new EngineResponse
            {
                SenderMessage = $"You have gone AFK. Press enter to return.",
                ReceiverMessage = $"{user.Username} has gone AFK: {user.AFKMessage}",
                Broadcast = true
            });
        }
    }
}
