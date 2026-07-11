using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models
{
    public class RoomExit
    {
        public int DestinationRoomId { get; set; }
        public string ExitName { get; set; } = "";
    }
}
