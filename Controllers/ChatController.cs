using Microsoft.AspNetCore.Mvc;
using Final_project.Models;
using Final_project.Services;

namespace Final_project.Controllers
{
    public class ChatController : Controller
    {
        private readonly GeminiService _geminiService;
        private readonly DatabaseHelper _dbHelper;

        public ChatController(IConfiguration configuration)
        {
            var apiKey = configuration["GeminiApiKey"] ?? "YOUR_API_KEY";
            _geminiService = new GeminiService(apiKey);
            _dbHelper = new DatabaseHelper();
        }

        public IActionResult Index(string sessionId = null)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(sessionId))
            {
                // Create a new session id
                sessionId = Guid.NewGuid().ToString();
                return RedirectToAction("Index", new { sessionId = sessionId });
            }

            ViewBag.SessionId = sessionId;
            ViewBag.Conversations = _dbHelper.GetSessionConversations(sessionId);
            ViewBag.AllSessions = _dbHelper.GetUserSessions(userId.Value);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string sessionId, string message)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return Unauthorized();

            if (string.IsNullOrWhiteSpace(message)) return BadRequest("Message cannot be empty");

            // Get conversation history BEFORE inserting current message
            var conversations = _dbHelper.GetSessionConversations(sessionId);
            var history = conversations.Select(c => (c.Role, c.Message)).ToList();

            // Save user message
            var userConv = new Conversation
            {
                UserId = userId.Value,
                Role = "user",
                Message = message,
                SessionId = sessionId,
                CreatedAt = DateTime.Now
            };
            _dbHelper.InsertConversation(userConv);
            
            // Assuming GeminiService returns a string. Let's wrap in try-catch
            string aiResponse = "";
            try 
            {
                aiResponse = await _geminiService.GetResponseAsync(message, history);
            }
            catch (Exception ex)
            {
                aiResponse = "Error: " + ex.Message;
            }

            // Save AI message
            var aiConv = new Conversation
            {
                UserId = userId.Value,
                Role = "model",
                Message = aiResponse,
                SessionId = sessionId,
                CreatedAt = DateTime.Now
            };
            _dbHelper.InsertConversation(aiConv);

            return Json(new { response = aiResponse });
        }

        public IActionResult History()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var sessions = _dbHelper.GetUserSessions(userId.Value);
            return View(sessions);
        }
    }
}
