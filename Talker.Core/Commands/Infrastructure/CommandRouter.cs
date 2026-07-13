using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands.Utilities
{
    /// <summary>
    /// Finds the correct command from the CommandRequest
    /// </summary>
    public class CommandRouter
    {
        private readonly IEnumerable<ICommandAction> _commands;

        public CommandRouter(IEnumerable<ICommandAction> commands)
        {
            _commands = commands;
        }

        public async Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            var command = _commands.FirstOrDefault(
                c => c.CommandName.Equals(request.Command,
                StringComparison.OrdinalIgnoreCase));

            if(command == null)
            {
                return $"Unkown command: {request.Command}";
            }

            return await command.ExecuteAsync(user, request);
        }
    }
}
