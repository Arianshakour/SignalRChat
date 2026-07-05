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
        private readonly IOnlineUserService _onlineUserService;
        public ChatService(ChatDbContext context, IOnlineUserService onlineUserService)
        {
            _context = context;
            _onlineUserService = onlineUserService;
        }

        public async Task<ChatMessageDto> SaveMessageAsync(SendMessageDto dto,string senderConnectionId)
        {
            var entity = new Message
            {
                Text = dto.Message,
                CreatedAt = DateTime.Now
            };

            _context.Messages.Add(entity);

            await _context.SaveChangesAsync();

            //فرستنده پیام
            var sender = _onlineUserService.Get(senderConnectionId);

            OnlineUserDto? receiver = null;

            if (!string.IsNullOrWhiteSpace(dto.ReceiverConnectionId))
            {
                receiver =_onlineUserService.Get(dto.ReceiverConnectionId);
            }
            return new ChatMessageDto
            {
                Id = entity.Id,

                Text = entity.Text,

                Time = entity.CreatedAt.ToString("HH:mm"),

                Sender = sender?.UserName ?? "",

                SenderConnectionId = senderConnectionId,

                ReceiverConnectionId = dto.ReceiverConnectionId,

                IsPrivate = dto.ReceiverConnectionId != null
            };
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
