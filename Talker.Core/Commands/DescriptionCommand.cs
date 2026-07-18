using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    // This does not actually send a user AFK yet.

    public class DescriptionCommand : ICommandAction
    {
        public string CommandName => UserCommands.Desc;

        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            if (request.Arguments.Count == 0)
            {
                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = $"Your current description is: {user.Description}"
                });
            }

            var newDescription = string.Join(" ", request.Arguments);

            user.Description = newDescription;

            return Task.FromResult(new EngineResponse
            {
                SenderMessage = $"Your new description is: {user.Description}",
                ReceiverMessage = $"{user.Username} just set their description to: {user.Description}",
                Broadcast = true
            });
        }
    }
}
