namespace Talker.Core.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = null!;
        public string RoomDescription { get; set; } = "No description has been set";
        public List<int> ConnectedRooms { get; set; } = new();
        public string Topic { get; set; } = "No topic has been set!";
    }
}
