using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Models;
using Talker.Core.Models.Responses;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Core.Engine
{
    public class TalkerEngine
    {
        private readonly CommandParser _parser;
        private readonly CommandRouter _router;
        private readonly ChatService _chatService;

        public TalkerEngine(
            CommandParser parser, 
            CommandRouter router,
            ChatService chatService)
        {
            _parser = parser;
            _router = router;
            _chatService = chatService;
        }

        public async Task<EngineResponse> ProcessInput(User user, string input)
        {
            // Checks what the message is from the user
            var request = _parser.Parse(input);

            if(request.IsCommand)
            {
                var result = await _router.ExecuteAsync(user, request);

                return new EngineResponse
                {
                    Broadcast = false,
                    SenderMessage = result
                };
            }

            return _chatService.BuildChat(user, request.Message);
        }
    }
}
