using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRChat.Application.Storage
{
    public static class OnlineUsers
    {
        //این کلاس برای نگه داری کاربران انلاین است
        //چرا بصورت خروجی Dto باشد که دیگه دیکشنری ننویسیم ننوشتیم ؟
        //چون با دیکشنری راحت به اون شناسه کانکشن دستری داریم تا بریم تو اون Dto
        //توی کلاس chathub منطورمه که راحت تر میشه
        //اگر از دیکشنری معمولی استفاده کنی
        //و همزمان چند کاربر وصل شوند یا قطع شوند، ممکن است با خطاهای همزمانی رو به رو شیم
        //ConcurrentDictionary برای دسترسی همزمان چند Thread طراحی شده است و برای این سناریو مناسب‌تر است
        public static ConcurrentDictionary<string, OnlineUser> Users { get; }
            = new();
    }
}
