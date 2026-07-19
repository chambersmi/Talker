using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands.Utilities
{
    /// <summary>
    /// Finds the correct command from the CommandRequest
    /// </summary>
    public class CommandRouter
    {
        private readonly Dictionary<string, ICommandAction> _commands;

        public CommandRouter(IEnumerable<ICommandAction> commands)
        {
            _commands = commands.ToDictionary(
                c => c.CommandName,
                StringComparer.OrdinalIgnoreCase);
        }

        public async Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            if(_commands.TryGetValue(request.Command, out var command))
            {                
                return await command.ExecuteAsync(user, request);
            }

            return new EngineResponse
            {
                SenderMessage = $"Unknown Command: {request.Command}"
            };
        }
    }
}
