using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Responses
{
    public class EngineResponse
    {
        public string SenderMessage { get; set; } = string.Empty;
        public bool Broadcast { get; set; }
        public string ReceiverMessage { get; set; } = string.Empty;

        public static EngineResponse Text(string message)
        {
            return new EngineResponse
            {
                SenderMessage = message
            };
        }
    }
}
