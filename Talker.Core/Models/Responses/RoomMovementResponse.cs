using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Responses
{
    public class RoomMovementResponse : EngineResponse
    {
        public int PreviousRoomId { get; set; }
        public int CurrentRoomId { get; set; }
    }
}
