using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Models;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Core.Commands
{
    public class LookCommand : ICommandAction
    {
        private readonly RoomService _roomService;

        public LookCommand(RoomService roomService)
        {
            _roomService = new RoomService();
        }

        public string CommandName { get; } = "look";

        public async Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            // Find the users current room
            var room = _roomService.GetRoom(user.CurrentRoomId);

            // Return the room description
            if(room == null)
            {
                return await Task.FromResult("There is not a room description for this.");
            }

            // Get Exits
            var exits = room.ConnectedRooms
                .Select(id => _roomService.GetRoom(id)?.RoomName)
                .Where(n => n != null);


            var description =
                $"{room.RoomName}\n\n{room.RoomDescription}\n" +
                $"Exits: {string.Join(", ", exits)}";

            return await Task.FromResult(description);
        }
    }
}
