namespace AI.API.Models;

public class ChatRequest
{
    public List<ChatMessage> Messages { get; set; } = new();
    public string? SystemPrompt { get; set; }
}
