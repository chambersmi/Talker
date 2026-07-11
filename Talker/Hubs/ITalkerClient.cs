
namespace Talker.Hubs
{
    public interface ITalkerClient
    {
        Task ReceiveMessage(string input);
    }
}
