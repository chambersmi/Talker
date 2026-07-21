using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;

namespace Talker.Core.Services
{
    public class UserService
    {
        private readonly List<User> _onlineUsers = new();
        public IReadOnlyList<User> OnlineUsers => _onlineUsers;        

        public void AddUser(User user)
        {
            _onlineUsers.Add(user);
        }

        public void RemoveUser(User user)
        {
            _onlineUsers.Remove(user);
        }

        public User? GetUser(string username)
        {
            return _onlineUsers.FirstOrDefault(
                u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<User> GetUsersInRoom(int roomId)
        {
            return _onlineUsers.Where(u => u.CurrentRoomId == roomId);
        }

        //MCNOTE: Just added this
        public List<string> GetOnlineUsernames()
        {
            return _onlineUsers
                .OrderBy(u => u.Username)
                .Select(u => u.Username)
                .ToList();
        }

        public List<string> GetUsersInRoom(int roomId, Guid currentUserId)
        {
            return _onlineUsers
                .Where(u => u.CurrentRoomId == roomId && u.UserId != currentUserId)
                .Select(u => $"{u.Username} {u.Description}")
                .ToList();
        }

        public List<string> GetAllUsersLoggedOn()
        {
            return _onlineUsers
                .OrderBy(u => u.Username)
                .Select(u => $"{u.Username} {u.Description}\tRoom: {u.CurrentRoomId}")
                .ToList();
        }
    }
}
