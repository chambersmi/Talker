using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Engine
{
    public class TalkerEngine
    {
        private readonly CommandParser _parser;
        private readonly CommandRouter _router;

        public TalkerEngine(CommandParser parser, CommandRouter router)
        {
            _parser = parser;
            _router = router;
        }

        public async Task<string> ProcessInput(User user, string input)
        {
            var request = _parser.Parse(input);

            if(!request.IsCommand)
            {
                return $"{user.Username}: {request.Message}";
            }

            return await _router.ExecuteAsync(user, request);
        }
    }
}
