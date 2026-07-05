using Microsoft.AspNetCore.SignalR;
using SignalRChat.Application.Interfaces;
using SignalRChat.Web.Storage;

namespace SignalRChat.Web.Hubs
{
    public class ChatHub : Hub//حتما باید از این ارث بری کنه
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        //این متد جاوااسکریپت را صدا میزند و کنترلر را صدا نمیزند
        //فرق هاب این است
        //Clients یکی از پراپرتی های کلاس هاب است که ارث بری کردیم
        //میگه به تمامی کلاینت ها (کروم و فایرفاکس و .. ) یک ایونت با نام ReceiveMessage ارسال کن با پارامتراش
        public async Task SendMessage(string message)
        {
            var savedMessage = await _chatService.SaveMessageAsync(message);

            await Clients.All.SendAsync(
                "ReceiveMessage",
                savedMessage.Id,
                savedMessage.Text,
                savedMessage.CreatedAt.ToString("HH:mm"));
        }

        //Context یکی از پراپرتی های کلاس هاب است که ارث بری کردیم
        //که از طریق ان میتونیم شناسه کانکشن فعلی و نام و ... دیگر کاربر را بگیریم
        public async Task Join(string userName)
        {
            OnlineUsers.Users.TryAdd(// چرا Add نزاشتیم  چون اگر کلید از قبل وجود داشت، برنامه اکسپشن نمی‌دهد.
                Context.ConnectionId,
                    new OnlineUser
                    {
                        ConnectionId = Context.ConnectionId,//اینجا هم گذاشتم باز داشته باشم
                        UserName = userName
                    });

            await Clients.Others.SendAsync(
                "UserJoined",
                userName);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (OnlineUsers.Users.TryRemove(Context.ConnectionId, out var user))
            {
                await Clients.Others.SendAsync(
                    "UserLeft",
                    user.UserName);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
