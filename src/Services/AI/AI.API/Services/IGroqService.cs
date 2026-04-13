using AI.API.Models;

namespace AI.API.Services;

public interface IGroqService
{
    Task<string> ChatAsync(List<ChatMessage> messages, string systemPrompt);
}
