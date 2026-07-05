using Microsoft.EntityFrameworkCore;
using SignalRChat.Application.DTOs;
using SignalRChat.Application.Interfaces;
using SignalRChat.Domain.Entities;
using SignalRChat.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly ChatDbContext _context;

        public ChatService(ChatDbContext context)
        {
            _context = context;
        }

        public async Task<Message> SaveMessageAsync(string text)
        {
            var message = new Message
            {
                Text = text
            };

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            return message;
        }
        public async Task<List<ChatMessageDto>> GetMessagesAsync()
        {
            return await _context.Messages
                .OrderBy(x => x.CreatedAt)
                .Select(x => new ChatMessageDto
                {
                    Id = x.Id,
                    Text = x.Text,
                    Time = x.CreatedAt.ToString("HH:mm")
                }).ToListAsync();
        }
    }
}
