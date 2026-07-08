using System;
using System.Collections.Generic;
using System.Text;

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
        public DateTime LoginTime { get; set; }
        public DateTime LastActivity { get; set; }
    }

    public enum RoleEnum
    {
        Newbie = 0,
        User = 1,
        Wizard = 2,
        God = 3
    }

    public class Room
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = null!;
        public string RoomDescription { get; set; } = "No description has been set";
        public List<RoomExit> RoomExists { get; } = new();
        public List<User> Users { get; } = new();
        public string Topic { get; set; } = "No topic has been set!";
    }

    public class RoomExit
    {
        public int DestinationRoomId { get; set; }
        public string ExitName { get; set; } = "";
    }
}
