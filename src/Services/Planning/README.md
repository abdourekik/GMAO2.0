# 📅 PLANNING SERVICE - COMPLETE SETUP GUIDE

Planning Service is READY but needs final files from Claude Code!

Run this prompt in Claude Code:

```
Complete the Planning Service at D:\GMAO2.0\src\Services\Planning

I need you to create these missing files:

1. Planning.API/Controllers/ScheduleController.cs
   - CRUD for MaintenanceSchedule
   - Activate/Deactivate schedules
   - Manual execution trigger

2. Planning.API/Models/CreateScheduleRequest.cs and other DTOs

3. Planning.API/Middleware/CorrelationIdMiddleware.cs

4. Planning.API/Middleware/GlobalExceptionMiddleware.cs  

5. Planning.API/Models/ErrorResponse.cs

6. Planning.API/Program.cs with:
   - Serilog configuration
   - Hangfire configuration (use SQL Server storage)
   - PlanningDbContext registration
   - JWT authentication (same as other services)
   - Register ScheduleExecutionJob
   - Recurring job: ExecuteDueSchedulesAsync every 1 minute

7. Planning.API/appsettings.json with connection strings

8. Planning.API/Properties/launchSettings.json (port 5284)

9. All .csproj files with proper references

Use the same patterns as Analytics Service!
```

After Claude Code completes, run migrations and test!
