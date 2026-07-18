using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;

namespace Talker.Core.Services
{
    public class SessionService
    {
        private readonly Dictionary<string, Session> _sessions = new();
        public IReadOnlyCollection<Session> Sessions => _sessions.Values;
        private readonly UserService _userService;

        public SessionService(UserService userService)
        {
            _userService = userService;
        }

        public Session AddSession(string connectionId)
        {
            var session = new Session
            {
                ConnectionId = connectionId
            };

            _sessions[connectionId] = session;

            return session;
        }

        public void RemoveSession(string connectionId)
        {
            //if(_sessions.TryGetValue(connectionId, out var session))
            //{
            //    _userService.RemoveUser(session.User);
            //    _sessions.Remove(connectionId);
            //}
            _sessions.Remove(connectionId);
        }

        public Session? GetSession(string connectionId)
        {
            _sessions.TryGetValue(connectionId, out var session);

            return session;
        }

        public User? GetUser(string connectionId)
        {
            return GetSession(connectionId)?.User;
        }

        public void UpdateActivity(string connectionId)
        {
            var session = GetSession(connectionId);

            if(session != null)
            {
                session.LastActivity = DateTime.UtcNow;
            }
        }

        public IEnumerable<Session> GetSessionsInRoom(int roomId)
        {
            return _sessions.Values.Where(s =>
                s.User != null && s.User.CurrentRoomId == roomId);
        }
    }
}
