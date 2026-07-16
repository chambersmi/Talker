using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Responses
{
    public class TextResponse : EngineResponse
    {
        public TextResponse(string message)
        {
            SenderMessage = message;
            Broadcast = false;
        }
    }
}
