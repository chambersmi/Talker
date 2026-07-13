using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models
{
    public class Session
    {
        public string ConnectionId { get; set; } = string.Empty;
        public User User { get; set; } = null!;
        public DateTime ConnectedAt { get; set; } = DateTime.Now;
    }
}
