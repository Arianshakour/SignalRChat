using SignalRChat.Application.DTOs;
using SignalRChat.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.Interfaces
{
    public interface IChatService
    {
        Task<Message> SaveMessageAsync(string text);
        Task<List<ChatMessageDto>> GetMessagesAsync();
    }
}
