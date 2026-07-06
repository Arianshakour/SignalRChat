using Microsoft.AspNetCore.SignalR;
using SignalRChat.Application.DTOs;
using SignalRChat.Application.Interfaces;
using SignalRChat.Application.Storage;

namespace SignalRChat.Web.Hubs
{
    public class ChatHub : Hub//حتما باید از این ارث بری کنه
    {
        private readonly IChatService _chatService;
        private readonly IOnlineUserService _onlineUserService;

        public ChatHub(IChatService chatService, IOnlineUserService onlineUserService)
        {
            _chatService = chatService;
            _onlineUserService = onlineUserService;
        }
        //این متد برای ساده کردن کد خودمون و جلوگیری از تکرار برای اپدیت لیست کاربران انلاین است
        private async Task RefreshOnlineUsers()
        {
            var users = _onlineUserService.GetAll();//باید لیست کابران انلاین را بگیرد

            await Clients.All.SendAsync(
                "OnlineUsers",
                users);
        }

        private async Task SendMessageToClients(ChatMessageDto message,SendMessageDto request)
        {
            if (string.IsNullOrWhiteSpace(request.ReceiverConnectionId))
            {
                await Clients.All.SendAsync(
                    "ReceiveMessage",
                    message);

                return;
            }
            await Clients.Client(request.ReceiverConnectionId)
                    .SendAsync("ReceiveMessage", message);

            await Clients.Caller
                .SendAsync("ReceiveMessage", message);
        }

        //این متد جاوااسکریپت را صدا میزند و کنترلر را صدا نمیزند
        //فرق هاب این است
        //Clients یکی از پراپرتی های کلاس هاب است که ارث بری کردیم
        //میگه به تمامی کلاینت ها (کروم و فایرفاکس و .. ) یک ایونت با نام ReceiveMessage ارسال کن با پارامتراش
        //حذف کردیم و کلا یک متد ارسال پیام نوشتیم و داخلش هندل میکنیم که پابلیک است یا پرایوت
        //public async Task SendMessage(string message)
        //{
        //    var savedMessage = await _chatService.SaveMessageAsync(message);

        //    await Clients.All.SendAsync(
        //        "ReceiveMessage",
        //        savedMessage.Id,
        //        savedMessage.Text,
        //        savedMessage.CreatedAt.ToString("HH:mm"));
        //}
        public async Task SendMessage(SendMessageDto dto)
        {
            var message = await _chatService.SaveMessageAsync(dto,Context.ConnectionId);

            await SendMessageToClients(message, dto);
        }
        //Context یکی از پراپرتی های کلاس هاب است که ارث بری کردیم
        //که از طریق ان میتونیم شناسه کانکشن فعلی و نام و ... دیگر کاربر را بگیریم
        public async Task Join(string userName)
        {
            _onlineUserService.Add(
                Context.ConnectionId,
                userName);

            //await Clients.Others.SendAsync(
            //    "UserJoined",
            //    userName);
           
            //اینجا به کسی که جوین شده میگیم کانکشن ایدی تو این است
            await Clients.Caller.SendAsync(
                "MyConnectionId",
                Context.ConnectionId);

            await RefreshOnlineUsers();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_onlineUserService.Remove(Context.ConnectionId,out var user))
            {
                await Clients.Others.SendAsync(
                    "UserLeft",
                    user!.UserName);
            }

            await RefreshOnlineUsers();

            await base.OnDisconnectedAsync(exception);
        }
        //حذف کردیم و کلا یک متد ارسال پیام نوشتیم و داخلش هندل میکنیم که پابلیک است یا پرایوت
        //public async Task SendPrivateMessage(string connectionId,string message)
        //{
        //    await Clients.Client(connectionId).SendAsync(
        //        "ReceivePrivateMessage",message);
        //}
    }
}
