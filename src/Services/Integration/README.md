# 🔗 INTEGRATION SERVICE - COMPLETE SETUP GUIDE

Integration Service foundation is READY! Use Claude Code to complete it.

## 🎯 WHAT'S INCLUDED (8 FILES)

✅ **Integration.Domain/** (Complete!)
  - Entities: BaseEntity, Webhook, WebhookDelivery, EmailTemplate
  - Enums: WebhookStatus, DeliveryStatus, IntegrationType, ExportFormat

✅ **Integration.Infrastructure/** (Complete!)
  - Data: IntegrationDbContext, DbContextFactory
  - Services: IWebhookDeliveryService

⏳ **Integration.API/** (Needs completion via Claude Code)

---

## 🚀 CLAUDE CODE PROMPT

```
Complete the Integration Service at D:\GMAO2.0\src\Services\Integration

I need you to create the API layer with these files:

1. **Integration.API/Controllers/WebhookController.cs**
   Endpoints:
   - GET /api/webhook (list webhooks)
   - POST /api/webhook (create webhook subscription)
   - PUT /api/webhook/{id} (update webhook)
   - DELETE /api/webhook/{id} (delete webhook)
   - POST /api/webhook/{id}/test (test webhook delivery)
   - GET /api/webhook/{id}/deliveries (delivery history)

2. **Integration.API/Controllers/EmailController.cs**
   Endpoints:
   - GET /api/email/templates (list templates)
   - POST /api/email/templates (create template)
   - POST /api/email/send (send email)

3. **Integration.API/Controllers/ExportController.cs**
   Endpoints:
   - POST /api/export/equipment (export equipment to CSV/Excel)
   - POST /api/export/workorders (export work orders)
   - POST /api/export/inventory (export inventory)

4. **Integration.API/Models/** (DTOs)
   - CreateWebhookRequest.cs
   - WebhookResponse.cs
   - SendEmailRequest.cs
   - ExportRequest.cs

5. **Integration.API/Services/WebhookDeliveryService.cs**
   Implementation that:
   - Listens to RabbitMQ events
   - Delivers to registered webhooks
   - Handles retries
   - Logs delivery status

6. **Integration.API/Services/EmailService.cs**
   Implementation for sending emails (can be mock for now)

7. **Integration.API/Middleware/**
   - CorrelationIdMiddleware.cs
   - GlobalExceptionMiddleware.cs

8. **Integration.API/Program.cs**
   - Serilog, JWT, CORS
   - IntegrationDbContext with SQL Server
   - WebhookDeliveryService as background service
   - Auto migrations
   - [AllowAnonymous] for testing

9. **Integration.API/appsettings.json**
   - ConnectionString: GMAO_Integration
   - JwtSettings
   - RabbitMQ
   - Email settings (SMTP)

10. **Integration.API/Properties/launchSettings.json**
    - Port: 5288 (HTTP), 7288 (HTTPS)

11. **All .csproj files**
    Packages:
    - EF Core
    - RabbitMQ.Client
    - System.Net.Mail (for email)
    - ClosedXML (for Excel export)

12. **Update API Gateway**
    Add integration-route → http://localhost:5288

IMPORTANT:
- WebhookDeliveryService listens to events and delivers to webhooks
- Email service can be basic SMTP
- Export uses ClosedXML for Excel
- Use [AllowAnonymous] for testing
```

---

## 📦 AFTER CLAUDE CODE COMPLETES

### Create Database

```powershell
cd D:\GMAO2.0\src\Services\Integration\Integration.API

dotnet ef migrations add InitialCreate --project ..\Integration.Infrastructure --context IntegrationDbContext

dotnet ef database update --project ..\Integration.Infrastructure --context IntegrationDbContext

dotnet run
# → http://localhost:5288/swagger
```

---

## ✅ KEY FEATURES

- ✅ Webhook subscriptions
- ✅ Webhook delivery with retry
- ✅ Email integration
- ✅ Data export (CSV, Excel)
- ✅ Delivery tracking
- ✅ API key management

---

## 🧪 TESTING

1. **Create Webhook**
   - POST /api/webhook
   ```json
   {
     "name": "My Webhook",
     "url": "https://webhook.site/...",
     "events": "equipment.created,workorder.updated",
     "secret": "mysecret"
   }
   ```

2. **Test Webhook**
   - POST /api/webhook/{id}/test
   - Should deliver test payload to URL!

3. **Export Data**
   - POST /api/export/equipment
   - Downloads CSV/Excel file!

---

Backend: 12/12 services (100%) after completion! 🎉
