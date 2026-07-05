using SignalRChat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.Interfaces
{
    public interface IOnlineUserService
    {
        bool Add(string connectionId, string userName);

        bool Remove(string connectionId, out OnlineUserDto? user);

        List<OnlineUserDto> GetAll();

        OnlineUserDto? Get(string connectionId);
    }
}
