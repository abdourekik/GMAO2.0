# 📊 ANALYTICS SERVICE - COMPLETE SETUP GUIDE

## 🎯 Overview
The Analytics Service provides real-time KPIs, dashboards, and reporting for the GMAO 2.0 system.
- **Port:** 5283 (HTTP), 7283 (HTTPS)
- **Database:** GMAO_Analytics + reads from Equipment, WorkOrder, Inventory databases
- **Architecture:** Clean Architecture with 4 layers

---

## 📦 STEP 1: COPY FILES TO YOUR PROJECT

1. **Download the AnalyticsService folder**
2. **Copy it to:** `D:\GMAO2.0\src\Services\`
3. **Final structure:**
```
D:\GMAO2.0\src\Services\Analytics\
├── Analytics.Domain\
│   ├── Entities\
│   │   ├── BaseEntity.cs
│   │   └── DashboardSnapshot.cs
│   └── Events\
│       └── AnalyticsSnapshotCreatedEvent.cs
├── Analytics.Application\
│   └── (empty for now - will add CQRS later)
├── Analytics.Infrastructure\
│   ├── Data\
│   │   ├── AnalyticsDbContext.cs
│   │   └── ReadOnlyDbContexts.cs
│   ├── Messaging\
│   │   ├── IMessagePublisher.cs
│   │   └── MessagePublisher.cs
│   └── Services\
│       └── AnalyticsCalculationService.cs
└── Analytics.API\
    ├── Controllers\
    │   └── AnalyticsController.cs
    ├── Middleware\
    │   ├── CorrelationIdMiddleware.cs
    │   └── GlobalExceptionMiddleware.cs
    ├── Models\
    │   └── ErrorResponse.cs
    ├── Properties\
    │   └── launchSettings.json
    ├── Program.cs
    └── appsettings.json
```

---

## 🔧 STEP 2: ADD PROJECTS TO SOLUTION

**Run in PowerShell:**
```powershell
cd D:\GMAO2.0\src

# Add to solution
dotnet sln add Services\Analytics\Analytics.Domain\Analytics.Domain.csproj
dotnet sln add Services\Analytics\Analytics.Application\Analytics.Application.csproj
dotnet sln add Services\Analytics\Analytics.Infrastructure\Analytics.Infrastructure.csproj
dotnet sln add Services\Analytics\Analytics.API\Analytics.API.csproj
```

---

## 📦 STEP 3: INSTALL NUGET PACKAGES

**Run in PowerShell:**
```powershell
# Analytics.Infrastructure
cd D:\GMAO2.0\src\Services\Analytics\Analytics.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.0
dotnet add package RabbitMQ.Client --version 6.8.1

# Analytics.API
cd ..\Analytics.API
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.0
dotnet add package Swashbuckle.AspNetCore --version 7.2.0
dotnet add package FluentValidation.AspNetCore --version 11.3.0
dotnet add package Serilog.AspNetCore --version 9.0.0
dotnet add package Serilog.Sinks.Console --version 6.0.0
dotnet add package Serilog.Sinks.File --version 6.0.0
dotnet add package Serilog.Enrichers.Environment --version 3.1.0
dotnet add package Serilog.Enrichers.Thread --version 4.0.0
dotnet add package AspNetCore.HealthChecks.SqlServer --version 9.0.2
dotnet add package AspNetCore.HealthChecks.RabbitMQ --version 9.0.1
```

---

## 🗄️ STEP 4: CREATE DATABASE & RUN MIGRATIONS

**Run in PowerShell:**
```powershell
cd D:\GMAO2.0\src\Services\Analytics\Analytics.API

# Create initial migration
dotnet ef migrations add InitialCreate --project ..\Analytics.Infrastructure --context AnalyticsDbContext

# Apply migration (creates GMAO_Analytics database)
dotnet ef database update --project ..\Analytics.Infrastructure --context AnalyticsDbContext
```

---

## 🚀 STEP 5: BUILD & RUN

**Build:**
```powershell
cd D:\GMAO2.0\src\Services\Analytics\Analytics.API
dotnet build
```

**Run:**
```powershell
dotnet run
```

**Expected Output:**
```
[17:50:00 INF] [AnalyticsService] Analytics Service starting up
[17:50:02 INF] [AnalyticsService] Now listening on: http://localhost:5283
[17:50:02 INF] [AnalyticsService] Analytics service ready to calculate KPIs
```

---

## 🧪 STEP 6: TEST THE ANALYTICS SERVICE

### 1. **Open Swagger**
```
http://localhost:5283/swagger
```

### 2. **Authorize with JWT**
- Login at Identity Service: http://localhost:5164/swagger
- Use credentials: `testuser@gmao.com` / `Test@123456`
- Copy the JWT token
- Click "Authorize" in Analytics Swagger
- Paste token (without "Bearer")

### 3. **Test Endpoints**

**GET /api/Analytics/dashboard**
- Returns complete dashboard with all KPIs
- Equipment, WorkOrder, Inventory analytics
- Maintenance KPIs (MTBF, MTTR)

**GET /api/Analytics/equipment**
- Equipment statistics
- By status (Active/Inactive/Maintenance)
- By category
- Average age

**GET /api/Analytics/workorders**
- Work order statistics
- Completion rate
- Average completion time
- By priority/type
- Overdue count

**GET /api/Analytics/inventory**
- Inventory statistics
- Total value
- Low stock/out of stock
- By category

**GET /api/Analytics/kpis**
- MTBF (Mean Time Between Failures)
- MTTR (Mean Time To Repair)
- Preventive vs Corrective ratio
- Total maintenance hours

---

## 📊 EXPECTED RESULTS

### Dashboard Overview Response:
```json
{
  "equipment": {
    "totalEquipment": 1,
    "activeEquipment": 1,
    "inactiveEquipment": 0,
    "maintenanceEquipment": 0,
    "retiredEquipment": 0,
    "equipmentByCategory": [
      {
        "category": "CNC Machines",
        "count": 1
      }
    ],
    "averageAge": 0.68
  },
  "workOrders": {
    "totalWorkOrders": 1,
    "openWorkOrders": 0,
    "assignedWorkOrders": 0,
    "inProgressWorkOrders": 1,
    "completedWorkOrders": 0,
    "cancelledWorkOrders": 0,
    "overdueWorkOrders": 0,
    "completionRate": 0,
    "averageCompletionTimeHours": 0,
    "workOrdersByPriority": [
      {
        "priority": "High",
        "count": 1
      }
    ],
    "workOrdersByType": [
      {
        "type": "Preventive",
        "count": 1
      }
    ]
  },
  "inventory": {
    "totalSpareParts": 1,
    "totalInventoryValue": 171.00,
    "lowStockParts": 1,
    "outOfStockParts": 0,
    "averageStockLevel": 2,
    "partsByCategory": [
      {
        "category": "Fluids & Lubricants",
        "count": 1
      }
    ]
  },
  "kpis": {
    "mtbf": 0,
    "mttr": 0,
    "preventiveCount": 1,
    "correctiveCount": 0,
    "preventiveVsCorrectiveRatio": 1,
    "totalMaintenanceHours": 0,
    "averageMaintenanceHours": 0
  },
  "generatedAt": "2026-02-19T22:50:00.000Z"
}
```

---

## 🔌 STEP 7: UPDATE API GATEWAY

**Add Analytics route to API Gateway:**

**Edit:** `D:\GMAO2.0\src\ApiGateway\appsettings.json`

**Add this route:**
```json
{
  "RouteId": "analytics-route",
  "ClusterId": "analytics-cluster",
  "Match": {
    "Path": "/analytics/{**catch-all}"
  },
  "Transforms": [
    {
      "PathPattern": "/api/{**catch-all}"
    }
  ]
}
```

**Add this cluster:**
```json
{
  "analytics-cluster": {
    "Destinations": {
      "destination1": {
        "Address": "http://localhost:5283"
      }
    }
  }
}
```

---

## ✅ VERIFICATION CHECKLIST

```
✅ Projects added to solution
✅ NuGet packages installed
✅ Database created (GMAO_Analytics)
✅ Service builds successfully
✅ Service runs on port 5283
✅ Swagger UI accessible
✅ Can authenticate with JWT
✅ Dashboard endpoint returns data
✅ All analytics endpoints working
✅ API Gateway routes to Analytics
```

---

## 🎯 FEATURES IMPLEMENTED

### ✅ **Cross-Database Analytics**
- Queries Equipment, WorkOrder, Inventory databases
- Real-time calculations (no caching yet)
- Multi-tenant isolation

### ✅ **Equipment Analytics**
- Total equipment count
- Status breakdown
- Category distribution
- Average equipment age

### ✅ **Work Order Analytics**
- Completion rates
- Average completion time
- Priority distribution
- Type distribution
- Overdue tracking

### ✅ **Inventory Analytics**
- Total inventory value
- Low stock alerts
- Out of stock tracking
- Category distribution

### ✅ **Maintenance KPIs**
- MTBF (Mean Time Between Failures)
- MTTR (Mean Time To Repair)
- Preventive vs Corrective ratio
- Total maintenance hours

### ✅ **Production-Quality Features**
- Serilog structured logging
- Global exception handling
- Correlation IDs
- JWT authentication
- Health checks
- Swagger documentation
- CORS enabled

---

## 🚀 NEXT STEPS

1. **Test all endpoints** with your existing data
2. **Verify calculations** are correct
3. **Add to API Gateway** for unified access
4. **Create dashboard UI** (React) to visualize
5. **Optional:** Add caching (Redis) for performance
6. **Optional:** Add SignalR for real-time updates

---

## 📝 NOTES

**Database Strategy:**
- Analytics Service reads directly from other databases
- No data duplication (single source of truth)
- Queries are read-only (no modifications)
- Multi-tenant filtering applied automatically

**Performance:**
- All queries are optimized with indexes
- No tracking for read operations
- Consider adding caching layer later

**Future Enhancements:**
- Historical snapshots (DashboardSnapshot table)
- Trend analysis over time
- Export to Excel/PDF
- Custom report builder
- Real-time SignalR updates

---

## 🎉 SUCCESS!

You now have a complete Analytics Service that:
- ✅ Calculates real-time KPIs
- ✅ Provides dashboard data
- ✅ Supports multi-tenancy
- ✅ Uses production-grade code
- ✅ Integrates with existing services

**7/12 services complete! 58% done!** 🚀

Ready to test? Run the service and check the dashboard endpoint!
