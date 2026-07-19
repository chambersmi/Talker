using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.Models.Enums;
using Talker.Core.Models.Responses;

namespace Talker.Core.Services
{
    public class ChatService
    {
        public EngineResponse BuildChat(User user, string message)
        {
            if(message.EndsWith("?"))
            {
                return new EngineResponse
                {
                    Broadcast = true,
                    SenderMessage = $"You ask: {message}",
                    ReceiverMessage = $"{user.Username} asks: {message}",
                    TerminalSendType = TerminalSendTypeEnum.Chat
                };
            }

            if(message.EndsWith("!"))
            {
                return new EngineResponse
                {
                    Broadcast = true,
                    SenderMessage = $"You exclaim: {message}",
                    ReceiverMessage = $"{user.Username} exclaims: {message}",
                    TerminalSendType = TerminalSendTypeEnum.Chat
                };
            }

            return new EngineResponse
            {
                Broadcast = true,
                SenderMessage = $"You say: {message}",
                ReceiverMessage = $"{user.Username} says: {message}",
                TerminalSendType = TerminalSendTypeEnum.Chat
            };
        }
        
    }
}
