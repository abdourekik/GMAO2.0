# Security Setup Guide - GMAO 2.0

This document explains how to configure secrets for local development using .NET User Secrets and environment variables.

## Overview

GMAO 2.0 uses **User Secrets** for secure local development. Secrets are stored **outside the project directory** and never committed to source control.

### What are User Secrets?

- Encrypted storage location on your development machine
- Separate from source code
- Windows: `%APPDATA%\Microsoft\UserSecrets\<user_secrets_id>\secrets.json`
- Mac/Linux: `~/.microsoft/usersecrets/<user_secrets_id>/secrets.json`

## Initial Setup

Each API project has been initialized with User Secrets. The UserSecretsId is stored in each `.csproj` file.

### Configured Projects

| Project | UserSecretsId |
|---------|---------------|
| Equipment.API | `dc0ca443-e972-4b3f-8083-60654f501e1e` |
| WorkOrder.API | `91217215-9547-4754-96e7-8580c3c5f7bb` |
| Identity.API | `669c3891-9641-4750-8f07-1fa36a2efbf7` |
| Notification.API | `ab851e2b-8541-4fd8-b844-8e9f8d003417` |
| ApiGateway | `09d3db4d-45a7-4fbe-95f8-4dad7a31bcdc` |

## Setting Up Secrets

### Method 1: Using .NET CLI (Recommended)

Navigate to each API project directory and set secrets:

#### Equipment Service

```bash
cd src/Services/Equipment/Equipment.API

# Database password
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=GMAO_Equipment;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"

# JWT Secret
dotnet user-secrets set "JwtSettings:Secret" "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"

# RabbitMQ Credentials
dotnet user-secrets set "RabbitMQ:HostName" "localhost"
dotnet user-secrets set "RabbitMQ:Port" "5672"
dotnet user-secrets set "RabbitMQ:UserName" "guest"
dotnet user-secrets set "RabbitMQ:Password" "guest"
```

#### WorkOrder Service

```bash
cd src/Services/WorkOrder/WorkOrder.API

# Database password
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=GMAO_WorkOrder;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"

# JWT Secret
dotnet user-secrets set "JwtSettings:Secret" "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"

# RabbitMQ Credentials
dotnet user-secrets set "RabbitMQ:HostName" "localhost"
dotnet user-secrets set "RabbitMQ:Port" "5672"
dotnet user-secrets set "RabbitMQ:UserName" "guest"
dotnet user-secrets set "RabbitMQ:Password" "guest"
```

#### Identity Service

```bash
cd src/Services/Identity/Identity.API

# Database password
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=GMAO_Identity;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"

# JWT Secret (must be the same across all services!)
dotnet user-secrets set "JwtSettings:Secret" "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"

# RabbitMQ Credentials
dotnet user-secrets set "RabbitMQ:HostName" "localhost"
dotnet user-secrets set "RabbitMQ:Port" "5672"
dotnet user-secrets set "RabbitMQ:UserName" "guest"
dotnet user-secrets set "RabbitMQ:Password" "guest"
```

#### Notification Service

```bash
cd src/Services/Notification/Notification.API

# RabbitMQ Credentials
dotnet user-secrets set "RabbitMQ:HostName" "localhost"
dotnet user-secrets set "RabbitMQ:Port" "5672"
dotnet user-secrets set "RabbitMQ:UserName" "guest"
dotnet user-secrets set "RabbitMQ:Password" "guest"
```

### Method 2: Direct JSON Editing

You can also edit the secrets.json file directly:

```bash
# Open secrets file in editor
dotnet user-secrets list --project src/Services/Equipment/Equipment.API
# Note the file path, then edit it directly
```

Example `secrets.json` structure:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=GMAO_Equipment;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "JwtSettings": {
    "Secret": "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest"
  }
}
```

## Required Secrets by Service

### Equipment.API, WorkOrder.API, Identity.API

Required secrets:
- **ConnectionStrings:DefaultConnection** - SQL Server connection string with password
- **JwtSettings:Secret** - JWT signing key (minimum 32 characters, **MUST be identical across all services**)
- **RabbitMQ:HostName** - RabbitMQ server hostname
- **RabbitMQ:Port** - RabbitMQ server port
- **RabbitMQ:UserName** - RabbitMQ username
- **RabbitMQ:Password** - RabbitMQ password

### Notification.API

Required secrets:
- **RabbitMQ:HostName** - RabbitMQ server hostname
- **RabbitMQ:Port** - RabbitMQ server port
- **RabbitMQ:UserName** - RabbitMQ username
- **RabbitMQ:Password** - RabbitMQ password

### ApiGateway

No secrets required (uses ReverseProxy configuration only).

## Viewing Current Secrets

```bash
# List all secrets for a project
dotnet user-secrets list --project src/Services/Equipment/Equipment.API

# List all secrets for all projects
dotnet user-secrets list --project src/Services/Equipment/Equipment.API
dotnet user-secrets list --project src/Services/WorkOrder/WorkOrder.API
dotnet user-secrets list --project src/Services/Identity/Identity.API
dotnet user-secrets list --project src/Services/Notification/Notification.API
```

## Removing Secrets

```bash
# Remove a specific secret
dotnet user-secrets remove "JwtSettings:Secret" --project src/Services/Equipment/Equipment.API

# Clear all secrets for a project
dotnet user-secrets clear --project src/Services/Equipment/Equipment.API
```

## Security Best Practices

### DO:
- ✅ Use User Secrets for local development
- ✅ Use Azure Key Vault / AWS Secrets Manager for production
- ✅ Use strong, unique passwords for each environment
- ✅ Rotate secrets regularly (every 90 days minimum)
- ✅ Use the same JWT Secret across all services
- ✅ Keep `appsettings.Example.json` as a template without real values

### DON'T:
- ❌ Never commit `appsettings.Development.json` or `appsettings.Production.json`
- ❌ Never commit real secrets in `appsettings.json`
- ❌ Never share secrets via email, Slack, or other unsecured channels
- ❌ Never use production secrets in development
- ❌ Never hardcode secrets in source code

## Configuration Priority

.NET configuration follows this priority (highest to lowest):

1. **User Secrets** (Development only) - Overrides everything in Development
2. **Environment Variables** - Platform-agnostic
3. **appsettings.{Environment}.json** - Environment-specific
4. **appsettings.json** - Base configuration (no secrets!)

## Production Deployment

For production environments, use:

- **Azure**: Azure Key Vault + Managed Identity
- **AWS**: AWS Secrets Manager + IAM Roles
- **Docker**: Environment variables via docker-compose or Kubernetes secrets
- **On-Premise**: Environment variables or secure configuration management

Example environment variables:

```bash
# Linux/Mac
export ConnectionStrings__DefaultConnection="Server=prod-sql;Database=GMAO_Equipment;..."
export JwtSettings__Secret="ProductionSecretKey..."
export RabbitMQ__UserName="prod_user"
export RabbitMQ__Password="prod_password"

# Windows PowerShell
$env:ConnectionStrings__DefaultConnection="Server=prod-sql;Database=GMAO_Equipment;..."
$env:JwtSettings__Secret="ProductionSecretKey..."
$env:RabbitMQ__UserName="prod_user"
$env:RabbitMQ__Password="prod_password"
```

## Troubleshooting

### Secrets Not Loading

1. Verify User Secrets are initialized:
   ```bash
   dotnet user-secrets list --project src/Services/Equipment/Equipment.API
   ```

2. Check the UserSecretsId in `.csproj` file matches

3. Ensure you're running in Development environment:
   ```bash
   echo $ASPNETCORE_ENVIRONMENT  # Should be "Development"
   ```

### Connection String Issues

- Check SQL Server is running: `docker ps` (if using Docker)
- Verify password doesn't contain special characters that need escaping
- Test connection using SQL Server Management Studio or Azure Data Studio

### RabbitMQ Connection Issues

- Check RabbitMQ is running: `docker ps | grep rabbitmq`
- Verify RabbitMQ management UI: http://localhost:15672
- Default credentials: guest/guest (development only!)

## JWT Secret Important Notes

⚠️ **CRITICAL**: All services (Equipment, WorkOrder, Identity) **MUST** use the **SAME** JWT Secret!

If secrets don't match:
- Users authenticated by Identity Service won't be able to access other services
- JWT tokens will be rejected
- Authentication will fail with 401 Unauthorized errors

Generate a strong JWT secret:
```bash
# Generate a random 64-character secret (recommended)
openssl rand -base64 64 | tr -d '\n'
```

## Team Onboarding Checklist

When a new developer joins:

- [ ] Clone the repository
- [ ] Review `appsettings.Example.json` files
- [ ] Set up User Secrets for all services using commands above
- [ ] Verify SQL Server, RabbitMQ, and MongoDB are running
- [ ] Run database migrations
- [ ] Test each service starts successfully
- [ ] Verify inter-service communication works

## Support

If you encounter issues with secrets management:

1. Check this documentation
2. Review `appsettings.Example.json` for required configuration structure
3. Verify your development environment setup
4. Contact the DevOps team for production secret access

---

**Last Updated**: February 2026
**Maintained by**: GMAO 2.0 DevOps Team
