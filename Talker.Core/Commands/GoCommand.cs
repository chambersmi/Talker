using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.ParserRequest;
using Talker.Core.Services;

namespace Talker.Core.Commands
{
    public class GoCommand : ICommandAction
    {
        private readonly RoomService _roomService;
        public string CommandName => UserCommands.Go;

        public GoCommand(RoomService roomService)
        {
            _roomService = roomService;
        }

        public Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            if(request.Arguments.Count == 0)
            {
                return Task.FromResult("Go where?\n.go <roomname>");
            }

            var roomName = string.Join(" ", request.Arguments);

            var destination = _roomService.GetRoom(roomName);

            if(destination == null)
            {
                return Task.FromResult($"There is no room called {roomName}");
            }

            var currentRoom = _roomService.GetRoom(user.CurrentRoomId);

            if(currentRoom == null)
            {
                return Task.FromResult("You are lost in the void.");
            }

            if(destination.RoomId == currentRoom.RoomId)
            {
                return Task.FromResult("You're already there!");
            }

            if(!_roomService.CanTravel(currentRoom, destination))
            {
                return Task.FromResult($"You can't get to {destination.RoomName} from here");
            }

            _roomService.MoveUser(user, destination.RoomId);

            return Task.FromResult($"You walk to {destination.RoomName}");

        }
    }
}
