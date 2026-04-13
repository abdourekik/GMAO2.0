using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Integration.Infrastructure.Data;

namespace Integration.API.Services;

public interface IEmailService
{
    Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true);
    Task<bool> SendFromTemplateAsync(Guid templateId, string to, Dictionary<string, string>? variables = null);
}

public class EmailService : IEmailService
{
    private readonly IntegrationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IntegrationDbContext context,
        IConfiguration configuration,
        ILogger<EmailService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true)
    {
        var smtpHost = _configuration["Email:SmtpHost"];

        // Mock mode: no SMTP host configured
        if (string.IsNullOrEmpty(smtpHost))
        {
            _logger.LogInformation("[Email] MOCK → To={To} Subject={Subject}", to, subject);
            return true;
        }

        try
        {
            using var client = new SmtpClient(smtpHost)
            {
                Port = int.Parse(_configuration["Email:SmtpPort"] ?? "587"),
                EnableSsl = bool.Parse(_configuration["Email:EnableSsl"] ?? "true"),
                Credentials = new NetworkCredential(
                    _configuration["Email:Username"],
                    _configuration["Email:Password"])
            };

            var mail = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Email:FromAddress"] ?? "noreply@gmao.com",
                    _configuration["Email:FromName"] ?? "GMAO 2.0"),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };
            mail.To.Add(to);

            await client.SendMailAsync(mail);
            _logger.LogInformation("[Email] Sent → To={To} Subject={Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Email] Failed to send to {To}", to);
            return false;
        }
    }

    public async Task<bool> SendFromTemplateAsync(
        Guid templateId,
        string to,
        Dictionary<string, string>? variables = null)
    {
        var template = await _context.EmailTemplates.FindAsync(templateId);
        if (template == null)
        {
            _logger.LogWarning("[Email] Template {TemplateId} not found", templateId);
            return false;
        }

        var subject = ApplyVariables(template.Subject, variables);
        var body = ApplyVariables(template.Body, variables);

        return await SendAsync(to, subject, body, template.IsHtml);
    }

    private static string ApplyVariables(string text, Dictionary<string, string>? variables)
    {
        if (variables == null || variables.Count == 0) return text;
        foreach (var (key, value) in variables)
            text = text.Replace($"{{{{{key}}}}}", value);
        return text;
    }
}
