using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;

namespace Talker.Core.Services
{
    public class SessionService
    {
        private readonly Dictionary<string, Session> _sessions = new();
        public IReadOnlyDictionary<string, Session> Sessions => _sessions;

        public void AddSession(string connectionId, User user)
        {
            _sessions[connectionId] = new Session
            {
                ConnectionId = connectionId,
                User = user
            };
        }

        public void RemoveSession(string connectionId)
        {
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
    }
}
