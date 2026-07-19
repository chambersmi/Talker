using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;

namespace Talker.Core.Services
{
    public class RoomService
    {
        private readonly List<Room> _rooms = new();

        public RoomService()
        {
            SeedRooms();
        }

        //MCNOTE: REFACTOR
        private void SeedRooms()
        {
            var lobby = new Room
            {
                RoomId = 1,
                RoomName = "Lobby",
                RoomDescription = "You're in a lobby.",
                ConnectedRooms = new List<int>
                {
                    2, 3
                }
            };

            var office = new Room
            {
                RoomId = 2,
                RoomName = "Office",
                RoomDescription = "You're in an office",
                ConnectedRooms = new List<int>
                {
                    1, 3
                }
            };

            var lounge = new Room
            {
                RoomId = 3,
                RoomName = "Lounge",
                RoomDescription = "You're in a quiet lounge",
                ConnectedRooms = new List<int>
                {
                    2
                }
            };

            _rooms.Add(lobby);
            _rooms.Add(office);
            _rooms.Add(lounge);
        }

        public Room? GetRoom(int roomId)
        {
            return _rooms.FirstOrDefault(r => r.RoomId == roomId);            
        }

        public Room? GetRoom(string roomName)
        {
            return _rooms.FirstOrDefault(r => r.RoomName.Equals(roomName, StringComparison.OrdinalIgnoreCase));
        }

        public bool CanTravel(Room currentRoom, Room destination)
        {
            return currentRoom.ConnectedRooms.Contains(destination.RoomId);
        }

        public bool MoveUser(User user, int destinationRoomId)
        {
            var destination = GetRoom(destinationRoomId);

            if(destination == null)
            {
                return false;
            }

            user.CurrentRoomId = destinationRoomId;
            
            return true;

        }

        public Room GetStartingRoom()
        {
            return GetRoom(1)!;
        }
        
        public int RoomsCount()
        {
            return _rooms.Count;
        }
    }
}
