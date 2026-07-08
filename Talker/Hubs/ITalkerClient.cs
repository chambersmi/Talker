namespace Talker.Hubs
{
    public interface ITalkerClient
    {
        Task ReceiveMessage(string user, string message);
    }
}
