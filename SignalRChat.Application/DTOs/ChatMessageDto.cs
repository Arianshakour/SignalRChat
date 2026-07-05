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
    }
}
