using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.ParserRequest
{
    public class CommandParser
    {
        public CommandRequest Parse(string input)
        {
            input = input.Trim();

            if(string.IsNullOrWhiteSpace(input))
            {
                return new CommandRequest();
            }

            // If the string does not start with a '.': normal chat message
            if(!input.StartsWith('.'))
            {
                return new CommandRequest
                {
                    IsCommand = false,
                    RawInput = input,
                    Message = input
                };
            }

            // Remove the '.'
            input = input.Substring(1); //input[..1]

            // Remove any excess spaces
            var inputSection = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return new CommandRequest
            {
                IsCommand = true,
                RawInput = input,
                Command = inputSection[0].ToLower(),
                Arguments = inputSection.Skip(1).ToList() // skip the command
            };
        }
    }
}
