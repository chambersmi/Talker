using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models
{
    public class LoginState
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool CreatingAccount { get; set; }
    }
}
