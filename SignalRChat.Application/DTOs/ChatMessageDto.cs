using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.DTOs
{
    public class ChatMessageDto
    {
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string Sender { get; set; } = string.Empty;

        public string SenderConnectionId { get; set; } = string.Empty;

        public string? ReceiverConnectionId { get; set; }

        public bool IsPrivate { get; set; }
    }

}
