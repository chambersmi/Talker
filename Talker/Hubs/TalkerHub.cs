using Microsoft.AspNetCore.SignalR;
using Talker.Core.Commands;
using Talker.Core.Engine;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Hubs
{
    public class TalkerHub : Hub<ITalkerClient>
    {
        private readonly TalkerEngine _engine;

        public TalkerHub(TalkerEngine engine)
        {
            _engine = engine;         
        }

        public async Task ProcessInput(string input)
        {
            var request = new CommandRequest { Command = input };
            var commandList = new List<ITalkerCommand>
            {
                new LookCommand()
            };

            var sender = new CommandSender(commandList);
            
            var user = new User
            {
                Username = "Mike",
                CurrentRoomId = 1
            };

            string result = sender.ExecuteAsync(user, request).GetAwaiter().GetResult();

            Console.WriteLine($"Command Result: {result}");

            var output = _engine.ProcessInput(user, input);

            await Clients.Caller.ReceiveMessage(output);
        }
    }
}
