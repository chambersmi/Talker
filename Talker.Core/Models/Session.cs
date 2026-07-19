using Talker.Core.Models.Enums;

namespace Talker.Core.Models
{
    public class Session
    {
        public string ConnectionId { get; init; } = string.Empty;
        public User? User { get; set; }
        public SessionStateEnum State { get; set; } = SessionStateEnum.Connected;
        public DateTime ConnectedOn { get; init; } = DateTime.Now;
        public DateTime LastActivity { get; set; } = DateTime.Now;
        public LoginState LoginState { get; set; } = new();
    }
}
