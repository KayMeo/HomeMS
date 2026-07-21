using Microsoft.AspNetCore.Mvc;
using HomeMS.Application.Services;
using System.Security.Claims;

namespace HomeMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatsController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // 1. GET: api/chats/contacts
        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var contacts = await _chatService.GetContactListAsync(userId);
            return Ok(contacts);
        }

        // 2. GET: api/chats/history/{receiverId}
        [HttpGet("history/{receiverId}")]
        public async Task<IActionResult> GetHistory(Guid receiverId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var history = await _chatService.GetChatHistoryAsync(userId, receiverId);
            return Ok(history);
        }

        // 3. POST: api/chats/send
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SendMessageRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var msg = await _chatService.SendMessageAsync(userId, request.ReceiverId, request.MessageText);
            return Ok(msg);
        }
    }

    public class SendMessageRequest
    {
        public Guid ReceiverId { get; set; }
        public string MessageText { get; set; } = string.Empty;
    }
}