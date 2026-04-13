using AI.API.Models;
using AI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IGroqService _groqService;
    private readonly ILogger<AiController> _logger;

    public AiController(IGroqService groqService, ILogger<AiController> logger)
    {
        _groqService = groqService;
        _logger      = logger;
    }

    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health() => Ok(new { status = "healthy", service = "AI Service", timestamp = DateTime.UtcNow });

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        var systemPrompt = request.SystemPrompt ?? @"You are GMAO Assistant, an expert AI for industrial maintenance management (CMMS).
You help maintenance teams with:
- Work order creation and prioritization
- Equipment failure analysis and troubleshooting
- Preventive maintenance recommendations
- Spare parts and inventory advice
- Maintenance scheduling optimization
Be concise, practical, and focus on actionable recommendations. Respond in the same language the user writes in.";

        var reply = await _groqService.ChatAsync(request.Messages, systemPrompt);
        return Ok(new { reply });
    }

    [HttpPost("suggest-workorder")]
    public async Task<IActionResult> SuggestWorkOrder([FromBody] WorkOrderSuggestionRequest request)
    {
        var systemPrompt = @"You are a maintenance expert. Generate a structured work order suggestion in JSON format with these fields:
title, description, priority (Low/Medium/High/Critical), estimatedDuration (in hours), requiredSkills (array), recommendedParts (array), safetyNotes.
Respond ONLY with valid JSON, no markdown, no explanation.";

        var messages = new List<ChatMessage>
        {
            new() {
                Role    = "user",
                Content = $"Equipment: {request.EquipmentName} ({request.EquipmentType})\nSymptoms: {request.Symptoms}\n{(request.AdditionalContext != null ? "Context: " + request.AdditionalContext : "")}"
            }
        };

        var result = await _groqService.ChatAsync(messages, systemPrompt);
        return Ok(new { suggestion = result });
    }

    [HttpPost("analyze-equipment")]
    public async Task<IActionResult> AnalyzeEquipment([FromBody] EquipmentAnalysisRequest request)
    {
        var systemPrompt = @"You are a predictive maintenance expert. Analyze equipment health data and provide:
1. Risk level (Low/Medium/High/Critical)
2. Predicted failure probability in next 30 days
3. Root cause analysis
4. Top 3 recommended actions
5. Estimated cost of inaction vs. preventive maintenance
Be concise and data-driven.";

        var messages = new List<ChatMessage>
        {
            new() {
                Role    = "user",
                Content = $"Equipment: {request.EquipmentName} ({request.EquipmentType})\n" +
                          $"Total work orders: {request.TotalWorkOrders}\n" +
                          $"Failures last month: {request.FailuresLastMonth}\n" +
                          $"{(request.MaintenanceHistory != null ? "Maintenance history: " + request.MaintenanceHistory : "")}"
            }
        };

        var analysis = await _groqService.ChatAsync(messages, systemPrompt);
        return Ok(new { analysis });
    }
}
