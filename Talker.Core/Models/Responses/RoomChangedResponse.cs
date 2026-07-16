using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Responses
{
    public class RoomChangedResponse : EngineResponse
    {
        public int PreviousRoomId { get; set; }
        public int NewRoomId { get; set; }
        public string LeaveMessage { get; set; } = "";
        public string EnterMessage { get; set; } = "";
    }
}
