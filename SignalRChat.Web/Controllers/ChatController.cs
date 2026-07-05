using Microsoft.AspNetCore.Mvc;
using SignalRChat.Application.Interfaces;

namespace SignalRChat.Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _chatService.GetMessagesAsync();

            return View(messages);
        }
    }
}
