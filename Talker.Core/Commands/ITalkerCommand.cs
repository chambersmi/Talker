using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands
{
    public interface ITalkerCommand
    {
        string CommandName { get; }
        Task<string> ExecuteAsync(User user, CommandRequest request);
    }
}
