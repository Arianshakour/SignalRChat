using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.DTOs
{
    public class SendMessageDto
    {
        public string Message { get; set; } = string.Empty;

        public string? ReceiverConnectionId { get; set; }
    }
}
