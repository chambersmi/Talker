using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Commands.Utilities;
using Talker.Core.Common;
using Talker.Core.Models;
using Talker.Core.Models.Enums;
using Talker.Core.Models.Responses;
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

        //MCNOTE 4:
        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            if (request.Arguments.Count == 0)
            {
                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = "Go where?\n.Usage: .go <roomname>",
                    TerminalSendType = TerminalSendTypeEnum.System
                });
            }

            var roomName = string.Join(" ", request.Arguments);

            var roomDestination = _roomService.GetRoom(roomName);

            if(roomDestination == null)
            {
                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = "Go where?\nUsage: .go <room>",
                    TerminalSendType = TerminalSendTypeEnum.System
                });                
            }

            var currentRoom = _roomService.GetRoom(user.CurrentRoomId);

            if(currentRoom == null)
            {
                user.CurrentRoomId = 1;

                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = "You are lost in the void!\nI have placed you in the Lobby.",
                    TerminalSendType = TerminalSendTypeEnum.System
                });
            }

            if(roomDestination.RoomId == currentRoom.RoomId)
            {
                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = "You are already there!",
                    TerminalSendType = TerminalSendTypeEnum.System
                });                
            }

            if(!_roomService.CanTravel(currentRoom, roomDestination))
            {
                return Task.FromResult(new EngineResponse
                {
                    SenderMessage = $"You can't get to {roomDestination.RoomName} from here.",
                    TerminalSendType = TerminalSendTypeEnum.System
                });                
            }

            _roomService.MoveUser(user, roomDestination.RoomId);

            return Task.FromResult(new EngineResponse
            {
                SenderMessage = $"You walk to {roomDestination.RoomName}.",
                ReceiverMessage = $"{user.Username} goes to {roomDestination.RoomName}",
                TerminalSendType = TerminalSendTypeEnum.System,
                Broadcast = true
            });

        }
    }
}
