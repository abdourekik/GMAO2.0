# 📜 AUDIT SERVICE - COMPLETE SETUP GUIDE

Audit Service foundation is READY! Use Claude Code to complete it.

## 🎯 WHAT'S INCLUDED (6 FILES)

✅ **Audit.Domain/** (Complete!)
  - Entities: AuditLog, SecurityEvent
  - Enums: ActionType, EntityType, SecurityEventType, Severity
  
✅ **Audit.Infrastructure/** (Complete!)
  - Data: AuditDbContext (MongoDB with indexes)
  - Messaging: EventConsumer ⭐ (auto-listens to ALL RabbitMQ events!)
  
⏳ **Audit.API/** (Needs completion via Claude Code)

---

## 🚀 CLAUDE CODE PROMPT

```
Complete the Audit Service at D:\GMAO2.0\src\Services\Audit

I need you to create the API layer with these files:

1. **Audit.API/Controllers/AuditController.cs**
   Endpoints:
   - GET /api/audit (list with filters: userId, entityType, action, dateRange, pagination)
   - GET /api/audit/stats (total logs, by action, by entity, by user)
   - GET /api/audit/{id} (get by id)
   - GET /api/audit/search (advanced search)
   - GET /api/audit/export (export to CSV)

2. **Audit.API/Controllers/SecurityController.cs**
   Endpoints:
   - GET /api/security/events (list security events)
   - GET /api/security/stats (events by type, by severity)
   - GET /api/security/alerts (critical events)

3. **Audit.API/Models/** (Request/Response DTOs)
   - AuditLogResponse.cs
   - SecurityEventResponse.cs
   - AuditStatsResponse.cs

4. **Audit.API/Middleware/**
   - CorrelationIdMiddleware.cs
   - GlobalExceptionMiddleware.cs

5. **Audit.API/Program.cs**
   Configuration:
   - Serilog logging
   - MongoDB connection (AuditDbContext)
   - EventConsumer as hosted service ⭐
   - JWT authentication
   - CORS enabled
   - Health checks
   - [AllowAnonymous] on all controllers (for testing)

6. **Audit.API/appsettings.json**
   - MongoDB connection: mongodb://localhost:27017
   - Database name: GMAO_Audit
   - JwtSettings (same as other services)
   - RabbitMQ settings

7. **Audit.API/Properties/launchSettings.json**
   - Port: 5287 (HTTP), 7287 (HTTPS)

8. **All .csproj files**
   Packages:
   - MongoDB.Driver
   - RabbitMQ.Client
   - Serilog
   - JWT

9. **Update API Gateway**
   Add audit-route → http://localhost:5287

IMPORTANT:
- EventConsumer runs as BackgroundService
- Automatically logs ALL events from RabbitMQ
- MongoDB for high-volume logging
- Use [AllowAnonymous] on controllers
```

---

## 📦 AFTER CLAUDE CODE COMPLETES

### Run Service

```powershell
cd D:\GMAO2.0\src\Services\Audit\Audit.API
dotnet run
# → http://localhost:5287/swagger
```

MongoDB will be created automatically! No migrations needed!

---

## ✅ KEY FEATURES

- ✅ Auto-logs ALL system events
- ✅ Security event tracking
- ✅ Change history
- ✅ User activity tracking
- ✅ Compliance reporting
- ✅ Search & filter
- ✅ Export audit trails
- ✅ MongoDB for scalability

---

## 🧪 TESTING

1. **Check Automatic Logging**
   - Create a tenant in Tenant Service
   - Check Audit Service: GET /api/audit
   - See the tenant.created event logged automatically! 🎉

2. **Filter by Entity**
   - GET /api/audit?entityType=7 (Tenant)

3. **Export Audit Trail**
   - GET /api/audit/export

---

Backend: 11/12 services (92%) after completion!
