
using Talker.Core.Models.Responses;

namespace Talker.Hubs
{
    public interface ITalkerClient
    {
        Task ReceiveResponse(EngineResponse input);
        Task LoginSuccessful();
        Task LoginFailed(string reason);
        Task RefreshWhoList(List<string> users);
    }
}
