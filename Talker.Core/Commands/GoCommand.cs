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

        public GoCommand(RoomService roomService)
        {
            _roomService = roomService;
        }

        public string CommandName => UserCommands.Go;

        public async Task<string> ExecuteAsync(User user, CommandRequest request)
        {
            if(request.Arguments.Count == 0)
            {
                return await Task.FromResult("Go where?\n.go <roomname>");
            }

            var destination = _roomService.GetRoom(request.Arguments[0]);
            Console.WriteLine($"DESTINATION: {destination}");

            if(destination == null)
            {
                return await Task.FromResult("That room doesn't exist.");
            }

            var currentRoomId = _roomService.GetRoom(user.CurrentRoomId);

            if(!_roomService.CanTravel(currentRoomId!, destination))
            {
                return await Task.FromResult("You can't go there from here.");
            }

            user.CurrentRoomId = destination.RoomId;

            return await Task.FromResult($"You enter {destination.RoomName}");

        }
    }
}
