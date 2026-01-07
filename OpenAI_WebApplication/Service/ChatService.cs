using OpenAI;
using OpenAI.Chat;
using OpenAI_WebApplication.Models;

namespace OpenAI_WebApplication.Service
{
    public class ChatService
    {

        private readonly OpenAIClient _client;

        public ChatService(IConfiguration configuration)
        {
            string apiKey = configuration["OpenApiKey:ApiKey"];
            _client = new OpenAIClient(apiKey);
        }

        /// <summary>
        /// Sends chat history to gpt-4o-mini using streaming for typing effect
        /// </summary>
        public async IAsyncEnumerable<string> SendMessageStreamingAsync(List<Message> history)
        {
            // Convert your MVC messages to OpenAI ChatMessage objects
            var chatMessages = history.Select(m =>
                m.Role.ToLower() switch
                {
                    "user" => (ChatMessage)new UserChatMessage(m.Content),
                    "assistant" => new AssistantChatMessage(m.Content),
                    _ => new SystemChatMessage(m.Content)
                }
            ).ToList();

            var chatClient = _client.GetChatClient("gpt-4o-mini");

            // Stream the AI response token by token
            await foreach (var update in chatClient.CompleteChatStreamingAsync(chatMessages))
            {
                foreach (var content in update.ContentUpdate)
                {
                    yield return content.Text; // send each chunk as it arrives
                }
            }
        }





    }
}
