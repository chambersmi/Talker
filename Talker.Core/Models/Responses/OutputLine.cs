using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models.Enums;

namespace Talker.Core.Models.Responses
{
    public class OutputLine
    {
        public ResponseTypeEnum ResponseType { get; set; }
        public string Text { get; set; } = string.Empty;

    }
}
