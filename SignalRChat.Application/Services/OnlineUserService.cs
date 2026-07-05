using SignalRChat.Application.DTOs;
using SignalRChat.Application.Interfaces;
using SignalRChat.Application.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.Services
{
    public class OnlineUserService : IOnlineUserService
    {
        public bool Add(string connectionId, string userName)
        {
            return OnlineUsers.Users.TryAdd(// چرا Add نزاشتیم  چون اگر کلید از قبل وجود داشت، برنامه اکسپشن نمی‌دهد.
                connectionId,
                new OnlineUser
                {
                    ConnectionId = connectionId,//اینجا هم گذاشتم باز داشته باشم
                    UserName = userName
                });
        }

        public bool Remove(string connectionId, out OnlineUserDto? user)
        {
            user = null;

            if (!OnlineUsers.Users.TryRemove(connectionId, out var onlineUser))
                return false;

            user = new OnlineUserDto
            {
                UserName = onlineUser.UserName
            };

            return true;
        }

        public List<OnlineUserDto> GetAll()
        {
            return OnlineUsers.Users
                .Select(x => new OnlineUserDto
                {
                    ConnectionId = x.Key,

                    UserName = x.Value.UserName
                }).ToList();
        }

        public OnlineUserDto? Get(string connectionId)
        {
            if (!OnlineUsers.Users.TryGetValue(connectionId, out var user))
                return null;

            return new OnlineUserDto
            {
                UserName = user.UserName
            };
        }
    }
}
