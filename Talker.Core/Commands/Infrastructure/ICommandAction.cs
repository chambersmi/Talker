using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;

namespace Talker.Core.Commands.Utilities
{
    public interface ICommandAction
    {
        string CommandName { get; }
        Task<EngineResponse> ExecuteAsync(User user, CommandRequest request);
    }
}
