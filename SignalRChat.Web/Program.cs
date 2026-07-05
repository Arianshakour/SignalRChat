using Microsoft.EntityFrameworkCore;
using SignalRChat.Application.Interfaces;
using SignalRChat.Application.Services;
using SignalRChat.Infrastructure.Data;
using SignalRChat.Web.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ChatDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ChatAppDb"));
});
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IOnlineUserService, OnlineUserService>();
builder.Services.AddSignalR();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapHub<ChatHub>("/chatHub");//برای SignalR

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
