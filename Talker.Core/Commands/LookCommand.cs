using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    public class LookCommand : ITalkerCommand
    {
        public string CommandName { get; } = "look";

        public Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            return Task.FromResult($"You are standing in room #{user.CurrentRoomId}");
        }
    }
}
