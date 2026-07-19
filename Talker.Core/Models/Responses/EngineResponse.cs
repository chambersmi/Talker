using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models.Enums;

namespace Talker.Core.Models.Responses
{
    public class EngineResponse
    {
        public string SenderMessage { get; set; } = string.Empty;
        public bool Broadcast { get; set; }
        public string ReceiverMessage { get; set; } = string.Empty;
        public TerminalSendTypeEnum TerminalSendType { get; set; } = TerminalSendTypeEnum.System;

        public static EngineResponse Text(string message)
        {
            return new EngineResponse
            {
                SenderMessage = message,
                TerminalSendType = TerminalSendTypeEnum.System
            };
        }

        public static EngineResponse Error(string message)
        {
            return new EngineResponse
            {
                SenderMessage = message,
                TerminalSendType = TerminalSendTypeEnum.Error
            };
        }
    }
}
