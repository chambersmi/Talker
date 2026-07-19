using System;
using System.Collections.Generic;
using System.Text;

namespace Talker.Core.Models.Enums
{
    public enum ResponseTypeEnum
    {
        Chat,
        Error,
        Exit,
        Prompt,
        RoomDescription,
        RoomTitle,
        System,
        User
    }
}
