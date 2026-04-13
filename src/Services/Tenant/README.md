# 🏢 TENANT SERVICE - COMPLETE SETUP GUIDE

Tenant Service foundation is READY! Use Claude Code to complete it.

## 🎯 WHAT'S INCLUDED (10 FILES)

✅ **Tenant.Domain/** (Complete!)
  - Entities: BaseEntity, TenantEntity, TenantSettings
  - Enums: TenantStatus, SubscriptionPlan, IndustryType, TenantFeature
  - Events: TenantCreated, Updated, StatusChanged, SubscriptionChanged, Deleted

✅ **Tenant.Infrastructure/** (Complete!)
  - Data: TenantDbContext (with default tenant seed), DbContextFactory
  - Services: ITenantFeatureService, TenantFeatureService
  - Messaging: IMessagePublisher, MessagePublisher

⏳ **Tenant.API/** (Needs completion via Claude Code)

---

## 🚀 CLAUDE CODE PROMPT

Run this in Claude Code to complete the service:

```
Complete the Tenant Service at D:\GMAO2.0\src\Services\Tenant

I need you to create the API layer with these files:

1. **Tenant.API/Controllers/TenantController.cs**
   Endpoints:
   - GET /api/tenant (list with filters: status, subscriptionPlan, search, pagination)
   - GET /api/tenant/stats (total tenants, by status, by plan, active users)
   - GET /api/tenant/{id} (get by id)
   - POST /api/tenant (create new tenant)
   - PUT /api/tenant/{id} (update tenant)
   - DELETE /api/tenant/{id} (soft delete)
   - POST /api/tenant/{id}/activate (activate tenant)
   - POST /api/tenant/{id}/suspend (suspend tenant)
   - PUT /api/tenant/{id}/subscription (change subscription plan)
   - GET /api/tenant/{id}/features (get feature access)
   - GET /api/tenant/{id}/usage (get current usage vs limits)

2. **Tenant.API/Controllers/TenantSettingsController.cs**
   Endpoints:
   - GET /api/tenant/{tenantId}/settings (get all settings)
   - GET /api/tenant/{tenantId}/settings/{key} (get specific setting)
   - POST /api/tenant/{tenantId}/settings (create/update setting)
   - DELETE /api/tenant/{tenantId}/settings/{key} (delete setting)

3. **Tenant.API/Models/CreateTenantRequest.cs**
   Properties: name, displayName, contactEmail, contactPhone, subscriptionPlan

4. **Tenant.API/Models/UpdateTenantRequest.cs**
   Properties: displayName, description, contactEmail, contactPhone, address fields

5. **Tenant.API/Models/TenantResponse.cs**
   Response DTO with FromEntity() mapper

6. **Tenant.API/Models/TenantStatsResponse.cs**
   Stats DTO with counts

7. **Tenant.API/Models/UpdateSubscriptionRequest.cs**
   Properties: subscriptionPlan, effectiveDate

8. **Tenant.API/Middleware/CorrelationIdMiddleware.cs**

9. **Tenant.API/Middleware/GlobalExceptionMiddleware.cs**

10. **Tenant.API/Models/ErrorResponse.cs**

11. **Tenant.API/Program.cs**
   Configuration:
   - Serilog logging
   - TenantDbContext registration
   - TenantFeatureService registration
   - MessagePublisher registration
   - JWT authentication (same as other services)
   - CORS enabled
   - Health checks
   - Auto migrations

12. **Tenant.API/appsettings.json**
    Sections:
    - ConnectionStrings (DefaultConnection to GMAO_Tenant)
    - JwtSettings (same as other services)
    - RabbitMQ settings

13. **Tenant.API/Properties/launchSettings.json**
    Port: 5286 (HTTP), 7286 (HTTPS)

14. **All .csproj files**
    Packages needed:
    - Tenant.Infrastructure: EF Core, RabbitMQ.Client
    - Tenant.API: Serilog, JWT, Swagger, FluentValidation, HealthChecks

15. **Update API Gateway**
    Add tenant-route to D:\GMAO2.0\src\ApiGateway\appsettings.json

IMPORTANT:
- Use the same patterns as other services (Document, Planning, Analytics)
- Publish events after tenant creation/update/deletion
- Include subscription management endpoints
- Feature access control checks
- Usage limit tracking
- Multi-tenant awareness (all operations filtered by tenant)
```

---

## 📦 AFTER CLAUDE CODE COMPLETES

### 1. Create Migrations

```powershell
cd D:\GMAO2.0\src\Services\Tenant\Tenant.API

dotnet ef migrations add InitialCreate --project ..\Tenant.Infrastructure --context TenantDbContext

dotnet ef database update --project ..\Tenant.Infrastructure --context TenantDbContext
```

### 2. Run Service

```powershell
dotnet run
# → http://localhost:5286/swagger
```

---

## 🧪 TESTING

### 1. Create New Tenant

**POST /api/tenant**

```json
{
  "name": "acme-corp",
  "displayName": "ACME Corporation",
  "description": "Manufacturing company",
  "contactEmail": "admin@acme.com",
  "contactPhone": "+1-555-0100",
  "contactPerson": "John Smith",
  "subscriptionPlan": 2,
  "industryType": "Manufacturing",
  "addressLine1": "123 Industrial Blvd",
  "city": "Detroit",
  "state": "MI",
  "country": "USA"
}
```

### 2. Get Tenant Features

**GET /api/tenant/{id}/features**

Returns which features are enabled for this tenant

### 3. Get Usage Limits

**GET /api/tenant/{id}/usage**

Returns current usage vs max limits

### 4. Change Subscription

**PUT /api/tenant/{id}/subscription**

```json
{
  "subscriptionPlan": 3,
  "effectiveDate": "2026-03-01"
}
```

### 5. Suspend Tenant

**POST /api/tenant/{id}/suspend**

Changes status to Suspended

---

## ✅ FEATURES

- ✅ Tenant CRUD operations
- ✅ Subscription management (Free/Starter/Pro/Enterprise)
- ✅ Feature flags per tenant
- ✅ Usage limit tracking
- ✅ Multi-tenant isolation
- ✅ Tenant settings (key-value config)
- ✅ Status management (Active/Suspended/Trial/Expired)
- ✅ Branding (logo, colors)
- ✅ Localization (timezone, language, currency)
- ✅ Event-driven notifications

---

## 🎯 TECH STACK

- .NET 9 Clean Architecture
- SQL Server (GMAO_Tenant)
- RabbitMQ (event messaging)
- JWT Authentication
- Port: 5286

---

## 📊 PROGRESS

After completing Tenant Service:
**10/12 services (83%) complete!** 🎉

Remaining: Audit, Integration
