# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

GMAO 2.0 is a next-generation Computer-Aided Maintenance Management (CMMS) platform built with microservices architecture, AI/ML capabilities, and SaaS multi-tenancy. This is an end-of-studies project targeting industrial maintenance operations with predictive analytics and intelligent scheduling.

**Key Technologies:**
- Backend: ASP.NET Core 8/.NET 9, C# 12
- Architecture: Clean Architecture with CQRS pattern
- API Gateway: YARP (Yet Another Reverse Proxy)
- Message Broker: RabbitMQ with topic-based routing
- Databases: SQL Server (primary), MongoDB (documents), PostgreSQL (time-series), Redis (cache)
- Authentication: ASP.NET Identity with JWT tokens
- AI: AI.API calls Groq's hosted `llama-3.3-70b-versatile` over HTTP. There is no Python service and no trained model.

## Architecture

### Microservices Structure

Each .NET microservice follows Clean Architecture with 4 layers:
```
ServiceName/
├── Domain/           # Entities, Events (no dependencies)
├── Application/      # Business logic, DTOs (depends on Domain)
├── Infrastructure/   # DbContext, Messaging, External services
└── API/             # Controllers, Program.cs (ASP.NET Core)
```

**Current Services:**
- **Identity** (5164): Authentication, authorization, user/tenant management using ASP.NET Identity
- **Analytics** (5019): Cross-service KPIs; reads Equipment, WorkOrder and Inventory databases through read-only contexts
- **Equipment** (5279): Asset/equipment lifecycle management
- **WorkOrder** (5280): Work order and maintenance task management
- **Notification** (5281): Notifications over MongoDB, fanned out to browsers via SignalR
- **Inventory** (5282): Spare parts, suppliers, stock movements
- **Planning** (5284): Preventive maintenance schedules, executed by a Hangfire job
- **Document** (5285): File storage against MinIO
- **Tenant** (5286): Tenant settings, subscriptions, feature flags
- **Audit** (5287): Audit log and security events in MongoDB; consumes every event
- **Integration** (5288): Outbound webhooks, email templates, exports
- **AI** (5289): Groq-backed chat, work-order suggestion, equipment analysis

**Not built:** Billing, Kubernetes manifests, ERP integrations, mobile app.

### API Gateway Routing

YARP reverse proxy routes requests from the gateway to microservices:
- `/identity/*` → Identity Service (transforms to `/api/*`)
- `/equipment/*` → Equipment Service (transforms to `/api/*`)
- `/workorder/*` → WorkOrder Service (transforms to `/api/*`)
- `/notifications/*` → Notification Service (transforms to `/api/*`)

Routes are defined in `src/ApiGateway/appsettings.json` under `ReverseProxy` section.

### Multi-Tenancy

All entities include `TenantId` for data isolation. The `User` entity in Identity service links to a `Tenant`. Controllers extract `TenantId` from JWT claims to filter data per tenant.

### Event-Driven Communication

Services communicate via RabbitMQ using topic exchange (`gmao_events`):
- **Publishing:** Services use `IMessagePublisher` to publish events (e.g., `equipment.created`)
- **Consuming:** Background services (e.g., `RabbitMQListenerService` in Identity) consume events
- Routing keys follow pattern: `{resource}.{action}` (e.g., `equipment.created`, `workorder.updated`)

### Database Per Service

Each microservice has its own SQL Server database:
- `GMAO_Identity`: User accounts, roles, tenants
- `GMAO_Equipment`: Equipment/asset data
- `GMAO_WorkOrder`: Work orders and maintenance tasks
- Additional databases: `GMAO_Inventory`, `GMAO_Planning`, `GMAO_Analytics`, etc.

Connection strings use pattern: `Server=localhost,1433;Database=GMAO_{ServiceName};User Id=sa;Password=...;TrustServerCertificate=True`

## Development Commands

### Infrastructure Setup

Start all infrastructure services (SQL Server, MongoDB, Redis, RabbitMQ):
```bash
docker-compose up -d
```

Stop infrastructure:
```bash
docker-compose down
```

View infrastructure logs:
```bash
docker-compose logs -f [service-name]
```

### Database Migrations

Create a new migration (run from service Infrastructure layer):
```bash
cd src/Services/{ServiceName}/{ServiceName}.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../API
```

Apply migrations:
```bash
dotnet ef database update --startup-project ../API
```

Remove last migration:
```bash
dotnet ef migrations remove --startup-project ../API
```

Generate SQL script from migrations:
```bash
dotnet ef migrations script --startup-project ../API --output migration.sql
```

### Running Services

**Run API Gateway:**
```bash
cd src/ApiGateway
dotnet run
# Runs on http://localhost:5000 (configured port may vary)
```

**Run Individual Microservice:**
```bash
cd src/Services/{ServiceName}/{ServiceName}.API
dotnet run
# Check launchSettings.json for specific port
```

**Run All Services Simultaneously:**
Open multiple terminals and start each service, or use Visual Studio's multiple startup projects feature.

### Building and Testing

Build entire solution:
```bash
dotnet build src/GMAO2.0.sln
```

Build specific service:
```bash
cd src/Services/{ServiceName}/{ServiceName}.API
dotnet build
```

Run all tests:
```bash
dotnet test
```

Run tests with coverage:
```bash
dotnet test /p:CollectCoverage=true
```

Run specific test project:
```bash
dotnet test tests/UnitTests/{ServiceName}.UnitTests/
```

### Code Quality

Restore NuGet packages:
```bash
dotnet restore
```

Clean build artifacts:
```bash
dotnet clean
```

## Key Patterns and Conventions

### Controllers

- Use `[ApiController]` and `[Route("api/[controller]")]` attributes
- Apply `[Authorize]` for protected endpoints, `[AllowAnonymous]` for public ones
- Extract `TenantId` from JWT claims: `User.FindFirst("TenantId")?.Value`
- Extract `UserId` from claims: `User.FindFirst(ClaimTypes.NameIdentifier)?.Value`
- Return consistent response formats with status codes

### Entities

All entities inherit from `BaseEntity` which includes:
```csharp
public Guid Id { get; set; }
public Guid TenantId { get; set; }
public DateTime CreatedAt { get; set; }
public string? CreatedBy { get; set; }
public DateTime? UpdatedAt { get; set; }
public string? UpdatedBy { get; set; }
public bool IsDeleted { get; set; }
```

Use soft deletes (`IsDeleted = true`) instead of hard deletes.

### DbContext Configuration

- Configure entity relationships in `OnModelCreating`
- Add indexes for `TenantId` and frequently queried fields
- Use appropriate column types (e.g., `decimal(18,2)` for prices)
- Set `IsRequired()` and `HasMaxLength()` for string properties

### JWT Authentication

JWT settings in `appsettings.json`:
```json
"JwtSettings": {
  "Secret": "...",
  "Issuer": "GMAO2.0",
  "Audience": "GMAO2.0-Users",
  "ExpirationMinutes": 60
}
```

Tokens include claims: `sub` (UserId), `email`, `TenantId`, `role`

### RabbitMQ Messaging

**Publishing Events:**
```csharp
_messagePublisher.PublishEquipmentCreated(new EquipmentCreatedEvent { ... });
```

**Consuming Events:**
Implement background service inheriting from `BackgroundService`, declare queues, bind to exchange with routing keys, and process messages.

### CORS Configuration

Development uses `AllowAll` policy. In production, configure specific origins in `appsettings.json` or environment variables.

## Environment Variables

Key variables (see `.env.example` for complete list):
- `SQL_SERVER_PASSWORD`: SQL Server SA password (default: `YourStrong@Passw0rd`)
- `RABBITMQ_USER/PASSWORD`: RabbitMQ credentials (default: `guest/guest`)
- `JWT_SECRET`: JWT signing key (minimum 32 characters)
- `MONGODB_PASSWORD`, `REDIS_PASSWORD`, `POSTGRES_PASSWORD`: Database credentials
- Service ports: `IDENTITY_SERVICE_PORT`, `EQUIPMENT_SERVICE_PORT`, etc.

Copy `.env.example` to `.env` and update values for local development.

## Default Test Credentials

```
Admin: admin@gmao.com / Admin@123
Manager: manager@gmao.com / Manager@123
Technician: tech@gmao.com / Tech@123
```

## Common Development Tasks

### Adding a New Microservice

1. Create folder structure: `src/Services/{ServiceName}/` with Domain, Application, Infrastructure, API projects
2. Add DbContext in Infrastructure layer
3. Configure connection string in API's `appsettings.json`
4. Create migrations and update database
5. Implement controllers in API project
6. Add route and cluster to API Gateway's `appsettings.json`
7. Register message publisher/consumer if needed
8. Update docker-compose if containerizing

### Adding an Entity

1. Create entity class in `{Service}.Domain/Entities/` inheriting from `BaseEntity`
2. Add `DbSet` in `DbContext`
3. Configure entity in `OnModelCreating` (relationships, indexes, constraints)
4. Create migration and update database
5. Create DTOs in API project
6. Implement CRUD endpoints in controller

### Publishing Domain Events

1. Define event class in `{Service}.Domain/Events/`
2. Inject `IMessagePublisher` in controller or service
3. Call `Publish{EventName}()` method after state changes
4. Ensure routing key follows convention: `{resource}.{action}`

### Consuming Events

1. Create background service in API project inheriting from `BackgroundService`
2. Declare queue and bind to exchange with routing key pattern
3. Deserialize message body and process event
4. Register service in `Program.cs` using `AddHostedService`

## Important Notes

- **Never commit `.env` files** - they contain secrets
- **Use soft deletes** - set `IsDeleted = true` instead of removing records
- **Always filter by `TenantId`** - ensure data isolation in multi-tenant queries
- **Include audit fields** - set `CreatedBy`, `CreatedAt`, `UpdatedBy`, `UpdatedAt` appropriately
- **RabbitMQ must be running** - start via `docker-compose up -d` before running services that publish/consume events
- **SQL Server collation** - ensure databases use case-insensitive collation for string comparisons
- **EF Core version compatibility** - Some services use .NET 8, others .NET 9; check `.csproj` files for version alignment

## Monitoring and Management

- **SQL Server:** Connect via SSMS to `localhost,1433` (user: `sa`)
- **RabbitMQ Management UI:** http://localhost:15672 (guest/guest)
- **Redis:** Connect via `redis-cli` or Redis Desktop Manager to `localhost:6379`
- **MongoDB:** Connect via MongoDB Compass to `localhost:27017`
- **API Gateway Health:** http://localhost:5000/health
- **Service Health Endpoints:** `http://localhost:{port}/api/{controller}/health`

## Project Status

**Implemented:**
- Infrastructure via Docker Compose (SQL Server, MongoDB, Redis, RabbitMQ)
- API Gateway with YARP routing: 13 routes across 12 clusters
- All 12 services above, each with EF Core or MongoDB persistence, Serilog,
  correlation-ID and global-exception middleware, and health endpoints
- RabbitMQ event publishing (19 routing keys) with three consumers
- React front end: 17 pages, role-guarded routes, SignalR notifications
- Unit tests for the Planning recurrence rules, run by GitHub Actions

**Known gaps:**
- No transactional outbox: a service can commit and then fail to publish
- Tenant filtering is per query, not an EF Core global query filter
- Only the recurrence rules are covered by tests
- Services are not containerised; only the infrastructure is
- 14 transitive dependencies carry published security advisories

**Planned:**
- Multi-tenant billing and subscription management
- Advanced analytics and reporting
- ERP integrations (SAP, Odoo, Sage)
- Mobile application (React Native)
