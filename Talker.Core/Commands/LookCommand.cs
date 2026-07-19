using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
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
    public class LookCommand : ICommandAction
    {
        private readonly RoomService _roomService;
        private readonly UserService _userService;

        public LookCommand(RoomService roomService, UserService userService)
        {
            _roomService = roomService;
            _userService = userService;
        }

        public string CommandName => UserCommands.Look;

        public Task<EngineResponse> ExecuteAsync(User user, CommandRequest request)
        {
            // Find the users current room
            var room = _roomService.GetRoom(user.CurrentRoomId);

            // Return the room description
            if(room == null)
            {
                return Task.FromResult(EngineResponse.Text($"You are floating in the void!"));
            }

            var people = _userService.GetUsersInRoom(room.RoomId)
                //.Select(u => u.Username)
                .Select(u => $"{u.Username} - {u.Description}")
                
                .ToList();

            // Get Exits
            var exits = room.ConnectedRooms
                .Select(id => _roomService.GetRoom(id)?.RoomName)
                .Where(n => n != null)
                .Select(n => n!)
                .ToList();

            var getRoomInformation = GetRoomInformation(room, people, exits);

            //return Task.FromResult(EngineResponse.Text($"Testing.\n{getRoomInformation}"));
            return Task.FromResult(new EngineResponse
            {
                SenderMessage = getRoomInformation,
                TerminalSendType = TerminalSendTypeEnum.Room
            });
        }

        private string GetRoomInformation(Room room, List<string> people, List<string> exits) {

            var sb = new StringBuilder();

            sb.AppendLine($"Room: {room.RoomName}");

            // BLANK LINE
            sb.AppendLine();

            sb.AppendLine(room.RoomDescription);

            // BLANK LINE
            sb.AppendLine();

            sb.AppendLine("People Here:");
            if (people != null && people.Count > 1)
            {
                foreach(var person in people)
                {
                    sb.AppendLine(person);
                }
 
            }
            else
            {
                sb.AppendLine("You are alone here. :(");
                
            }

            // BLANK LINE
            sb.AppendLine();


            if (exits != null && exits.Count > 0)
            {
                sb.Append("Exits are: ");
                sb.AppendLine(string.Join(", ", exits));
            }

            // BLANK LINE
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(room.Topic))
            {
                sb.AppendLine($"Topic: {room.Topic}");
            }

            return sb.ToString().TrimEnd();
        }
    }
}
