using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using GameServer.Models;
using Network;

namespace GameServer.Managers
{
    class SessionManager : Singleton<SessionManager>
    {
        public Dictionary<int, NetConnection<NetSession>> Sessions = new Dictionary<int, NetConnection<NetSession>>();
        public Dictionary<long, bool> UserState = new Dictionary<long, bool>();

        public void AddSession(int characterId, NetConnection<NetSession> session)
        {
            this.Sessions[characterId] = session;
        }

        public void RemoveSession(int characterId)
        {
            this.Sessions.Remove(characterId);
        }

        public NetConnection<NetSession> GetSession(int characterId)
        {
            NetConnection<NetSession> session = null;
            this.Sessions.TryGetValue(characterId, out session);
            return session;
        }

        public void AddUserState(long userId, bool userState)
        {
            this.UserState[userId] = userState;
        }

        public void RemoveUserState(long userId)
        {
            this.UserState.Remove(userId);
        }

        public bool GetUserState(long userId)
        {
            bool userState;
            this.UserState.TryGetValue(userId, out userState);
            return userState;
        }
    }
}
