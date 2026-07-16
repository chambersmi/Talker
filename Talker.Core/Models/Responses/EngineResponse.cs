using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Responses
{
    public class EngineResponse
    {
        // Broadcast to the room
        public bool Broadcast { get; set; }

        // You say: Hello
        public string SenderMessage { get; set; } = string.Empty;

        // Name says: Hello
        public string ReceiverMessage { get; set; } = string.Empty;
    }
}
