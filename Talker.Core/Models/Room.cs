namespace Talker.Core.Models
{
    public record Room(int RoomId)
    {
        public string RoomName { get; set; } = null!;
        public string RoomDescription { get; set; } = "No description has been set";
        public List<RoomExit> RoomExists { get; } = new();
        public List<User> Users { get; } = new();
        public string Topic { get; set; } = "No topic has been set!";
    }
}
