using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.DTOs
{
    public class OnlineUserDto
    {
        public string UserName { get; set; } = string.Empty;

        public string ConnectionId { get; set; } = string.Empty;
    }
}
