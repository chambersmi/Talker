using System;
using System.Collections.Generic;
using System.Text;
using Talker.Core.Models;
using Talker.Core.ParserRequest;

namespace Talker.Core.Engine
{
    public class TalkerEngine
    {
        public string ProcessInput(User user, string input)
        {
            string reportingVerbs = string.Empty;

            if(input.EndsWith("?"))
            {
                reportingVerbs = "ask";
            }
            else if(input.EndsWith("!"))
            {
                reportingVerbs = "exclaim";
            }
            else
            {
                reportingVerbs = "say";
            }
            return $"You {reportingVerbs}: {input}";
        }

        public async Task Test()
        {
            var parser = new CommandParser();
            var request = parser.Parse(".look");
            Console.WriteLine($"Request Command: {request.Command}");
        }
    }
}
