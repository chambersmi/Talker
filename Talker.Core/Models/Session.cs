using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models
{
    public class Session
    {
        public string ConnectionId { get; init; } = string.Empty;
        public User User { get; init; } = null!;
        public DateTime ConnectedAt { get; init; } = DateTime.Now;
        public DateTime LastActivity { get; set; } = DateTime.Now;
    }
}
