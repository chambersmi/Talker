
using Talker.Core.Models.Responses;

namespace Talker.Hubs
{
    public interface ITalkerClient
    {
        Task ReceiveResponse(EngineResponse input);
    }
}
