using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models.Enums;

namespace Talker.Core.Models
{
    public class User
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = null!;
        public int CurrentRoomId { get; set; }
        public RoleEnum UserRole { get; set; } = RoleEnum.Newbie;
        public string Description { get; set; } = "is a newbie!";
        public bool IsAFK { get; set; } = false;
        public string AFKMessage { get; set; } = "is away from the keyboard!";
        public string? ConnectionId { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LastActivity { get; set; }
    }

}
