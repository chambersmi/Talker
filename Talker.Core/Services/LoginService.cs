using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Engine;
using Talker.Core.Models;
using Talker.Core.Models.Enums;
using Talker.Core.Models.Responses;

namespace Talker.Core.Services
{
    public class LoginService
    {
        private readonly TalkerEngine _engine;

        public LoginService(TalkerEngine engine)
        {
            _engine = engine;
        }

        public async Task<EngineResponse?> ProcessInput(Session session, string input)
        {
            switch (session.State)
            {
                case SessionStateEnum.EnteringUsername:

                    session.LoginState.Username = input.Trim();
                    session.State = SessionStateEnum.EnteringPassword;

                    return new EngineResponse
                    {
                        SenderMessage = "Password: ",
                        TerminalSendType = TerminalSendTypeEnum.Prompt
                    };


                case SessionStateEnum.EnteringPassword:

                    var user = new User
                    {
                        Username = session.LoginState.Password,
                        CurrentRoomId = 1,
                        LoginTime = DateTime.UtcNow
                    };

                    session.User = user;
                    session.State = SessionStateEnum.LoggedIn;

                    return new EngineResponse
                    {
                        SenderMessage = $"Welcome back {user.Username}!",
                        TerminalSendType = TerminalSendTypeEnum.System
                    };

                default:
                    Console.WriteLine("An error has occured with log in.");
                    break;
            }

            return null;
        }

        public async Task<EngineResponse> ShowInitialRoom(Session session)
        {
            return await _engine.ProcessInput(session.User!, ".look");
        }
    }
}
