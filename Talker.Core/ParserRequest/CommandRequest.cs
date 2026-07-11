using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.ParserRequest
{
    /*
     * Does it start with a '.'?
     * If Yes, IsCommand = true
     * If No, normal speech.
     */

    public class CommandRequest
    {
        // Returns true if the user prefixes a period (.):  hello! (false), .go (true)
        public bool IsCommand { get; init; }

        // Command:  .<command> Example: .go
        public string Command { get; init; } = string.Empty;

        // Get whatever user the type, whether its a command or "say"
        public string RawInput { get; init; } = string.Empty;

        // This follows a command that consumes arguments
        public List<string> Arguments { get; init; } = new();

        // IsCommand (false): empty
        // IsCommand (true): Send the message to the room
        public string Message { get; init; } = string.Empty;
    }
}
