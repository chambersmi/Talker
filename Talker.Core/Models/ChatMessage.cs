using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models.Enums;

namespace Talker.Core.Models
{
    [Obsolete]
    public class ChatMessage
    {
        public ChatTypeEnum ChatType { get; set; }
        public string SenderText { get; set; } = string.Empty;
        public string ReceiverText { get; set; } = string.Empty;
    }
}
