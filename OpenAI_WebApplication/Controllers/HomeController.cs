using Microsoft.AspNetCore.Mvc;
using OpenAI_WebApplication.Models;
using OpenAI_WebApplication.Service;
using System.Diagnostics;
using System.Text;

namespace OpenAI_WebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly ChatService _chatService;

        private static List<Message> ChatHistory = new List<Message>();
        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, ChatService chatService)
        {
            _logger = logger;
            _configuration = configuration;
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Chat(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return BadRequest("Please enter a message.");

            // Add user message to history
            ChatHistory.Add(new Message { Role = "user", Content = userInput });

            var responseBuilder = new StringBuilder();

            // Stream AI response
            await foreach (var chunk in _chatService.SendMessageStreamingAsync(ChatHistory))
            {
                responseBuilder.Append(chunk);
            }

            // Add AI response to history
            ChatHistory.Add(new Message { Role = "assistant", Content = responseBuilder.ToString() });

            // Return final AI response
            return Json(new { aiReply = responseBuilder.ToString() });
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
