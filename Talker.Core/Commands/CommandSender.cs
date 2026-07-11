using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    /// <summary>
    /// Finds the correct command from the CommandRequest
    /// </summary>
    public class CommandSender
    {
        private readonly IEnumerable<ITalkerCommand> _commands;

        public CommandSender(IEnumerable<ITalkerCommand> commands)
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
