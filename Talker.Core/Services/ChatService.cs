using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.Models.Enums;

namespace Talker.Core.Services
{
    public class ChatService
    {
        public ChatMessage CreateSay(User user, string message)
        {
            ChatTypeEnum type;

            if(message.EndsWith("?"))
            {
                type = ChatTypeEnum.Ask;
            }
            else if(message.EndsWith("!"))
            {
                type = ChatTypeEnum.Exclaim;
            }
            else
            {
                type = ChatTypeEnum.Say;
            }

            return type switch
            {
                ChatTypeEnum.Ask => new ChatMessage
                {
                    ChatType = type,
                    SenderText = $"You ask: {message}",
                    ReceiverText = $"{user.Username} asks: {message}"
                },

                ChatTypeEnum.Exclaim => new ChatMessage
                {
                    ChatType = type,
                    SenderText = $"You exclaim: {message}",
                    ReceiverText = $"{user.Username} exclaims: {message}"
                },

                ChatTypeEnum.Say => new ChatMessage
                {
                    ChatType = type,
                    SenderText = $"You say: {message}",
                    ReceiverText = $"{user.Username} says: {message}"
                },

                _ => new ChatMessage
                {
                    ChatType = ChatTypeEnum.Say,
                    SenderText = $"You say: {message}",
                    ReceiverText = $"{user.Username} says: {message}"
                }
            };
        }
    }
}
