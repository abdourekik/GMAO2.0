# GMAO 2.0 - TROUBLESHOOTING GUIDE
## Common Issues and Solutions

This guide contains solutions to problems you'll likely encounter. Bookmark this page!

---

## 🐳 DOCKER ISSUES

### Issue 1: Docker Desktop Won't Start

**Symptoms:**
- Docker Desktop stuck on "Starting..."
- Error: "Docker Desktop is not running"

**Solutions:**

**Solution A: Restart Docker**
```powershell
# Stop Docker
Stop-Service -Name "com.docker.service"

# Start Docker
Start-Service -Name "com.docker.service"

# Or restart from GUI
# Right-click Docker icon > Quit Docker Desktop
# Start Docker Desktop again
```

**Solution B: Reset Docker to Factory Defaults**
1. Open Docker Desktop
2. Settings > Troubleshoot > Reset to factory defaults
3. Wait for reset to complete
4. Restart Docker Desktop

**Solution C: Check WSL 2**
```powershell
# Check WSL version
wsl --status

# Update WSL
wsl --update

# Set WSL 2 as default
wsl --set-default-version 2
```

**Prompt for Claude:**
```
Claude, Docker Desktop won't start on Windows. 
Error message: [paste error if any]
Help me troubleshoot this issue for GMAO 2.0.
```

---

### Issue 2: Container Won't Start

**Symptoms:**
- Container exits immediately
- Status shows "Exited (1)"

**Solutions:**

**Check container logs:**
```powershell
docker logs <container-name-or-id>
```

**Check if port is already in use:**
```powershell
netstat -ano | findstr :<port-number>
# If port is in use, kill the process:
taskkill /PID <process-id> /F
```

**Remove and recreate container:**
```powershell
docker-compose down
docker-compose up -d <service-name>
```

**Prompt for Claude:**
```
Claude, my [service-name] container won't start in GMAO 2.0.
Logs: [paste docker logs output]
docker-compose.yml: [paste relevant section]
Help me fix this.
```

---

### Issue 3: Database Connection Refused

**Symptoms:**
- "Connection refused" or "Cannot connect to database"
- Services can't reach SQL Server/MongoDB

**Solutions:**

**Verify container is running:**
```powershell
docker ps | findstr sql
docker ps | findstr mongo
```

**Check connection string:**
```json
// Correct format for docker-compose services:
"Server=sqlserver;Database=GMAO_Identity;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"

// NOT localhost or 127.0.0.1 when in Docker
```

**Wait for database to be ready:**
```yaml
# In docker-compose.yml, add depends_on with health checks:
depends_on:
  sqlserver:
    condition: service_healthy
```

**Test connection manually:**
```powershell
# SQL Server
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourPassword123!

# MongoDB
docker exec -it mongodb mongosh --username root --password password123
```

**Prompt for Claude:**
```
Claude, I can't connect to database in GMAO 2.0.
Error: [paste connection error]
Connection string: [paste connection string]
Docker network: [paste docker network ls output]
Help me troubleshoot database connectivity.
```

---

### Issue 4: Port Already in Use

**Symptoms:**
- "Bind for 0.0.0.0:5432 failed: port is already allocated"

**Solutions:**

**Find what's using the port:**
```powershell
netstat -ano | findstr :<port>
```

**Kill the process:**
```powershell
taskkill /PID <process-id> /F
```

**Or change port in docker-compose.yml:**
```yaml
ports:
  - "5433:5432"  # Use different host port
```

**Prompt for Claude:**
```
Claude, I'm getting "port already in use" error for port [PORT] in GMAO 2.0.
How do I fix this? Should I change the port or kill the process?
```

---

## 🔨 .NET BUILD ISSUES

### Issue 5: NuGet Package Restore Fails

**Symptoms:**
- "Package 'X' could not be found"
- Build fails due to missing packages

**Solutions:**

**Clear NuGet cache:**
```powershell
dotnet nuget locals all --clear
```

**Restore packages explicitly:**
```powershell
dotnet restore
```

**Check NuGet sources:**
```powershell
dotnet nuget list source
```

**Add NuGet.org source if missing:**
```powershell
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
```

**Prompt for Claude:**
```
Claude, NuGet package restore is failing in GMAO 2.0.
Error: [paste error]
Project file: [paste .csproj content]
Help me fix package restoration.
```

---

### Issue 6: Entity Framework Migrations Fail

**Symptoms:**
- "Unable to create migration"
- "No DbContext found"

**Solutions:**

**Ensure you're in correct directory:**
```powershell
cd src\Services\Identity\Infrastructure
```

**Add migration with explicit context:**
```powershell
dotnet ef migrations add InitialCreate `
  --project . `
  --startup-project ..\API `
  --context ApplicationDbContext `
  --output-dir Persistence\Migrations
```

**Update database:**
```powershell
dotnet ef database update `
  --project . `
  --startup-project ..\API `
  --context ApplicationDbContext
```

**If migration exists but won't apply:**
```powershell
# Remove last migration
dotnet ef migrations remove

# Or drop database and recreate
dotnet ef database drop --force
dotnet ef database update
```

**Prompt for Claude:**
```
Claude, Entity Framework migration is failing in GMAO 2.0.
Error: [paste error]
DbContext: [paste DbContext code]
Project structure: [describe folder structure]
Help me fix EF Core migrations.
```

---

### Issue 7: Dependency Injection Fails

**Symptoms:**
- "Unable to resolve service for type 'X'"
- NullReferenceException on injected services

**Solutions:**

**Register service in Program.cs:**
```csharp
// For interfaces
builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();

// For classes
builder.Services.AddScoped<EquipmentService>();

// For generic repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
```

**Check service lifetime:**
- **Transient**: Created every time requested
- **Scoped**: One per request
- **Singleton**: One for application lifetime

```csharp
// Use AddTransient, AddScoped, or AddSingleton accordingly
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
```

**For multiple implementations:**
```csharp
// Register all implementations
builder.Services.AddScoped<INotificationService, EmailNotificationService>();
builder.Services.AddScoped<INotificationService, SmsNotificationService>();

// Inject IEnumerable<INotificationService>
```

**Prompt for Claude:**
```
Claude, I'm getting DI error in GMAO 2.0:
Error: Unable to resolve service for type '[TYPE]'
My Program.cs DI setup: [paste DI configuration]
Interface: [paste interface]
Implementation: [paste implementation]
Help me fix dependency injection.
```

---

### Issue 8: CORS Error in API

**Symptoms:**
- "Access blocked by CORS policy"
- Browser console shows CORS error

**Solutions:**

**Add CORS policy in Program.cs:**
```csharp
var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

var app = builder.Build();

// Use CORS (IMPORTANT: before UseAuthorization)
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
```

**For production (specific origins):**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecific",
        builder =>
        {
            builder
                .WithOrigins("https://gmao.edisolutions.tn")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
});
```

**Prompt for Claude:**
```
Claude, I'm getting CORS error in GMAO 2.0.
Frontend URL: [URL]
API URL: [URL]
Error: [paste error]
Help me configure CORS properly.
```

---

## ⚛️ REACT ISSUES

### Issue 9: npm install Fails

**Symptoms:**
- "npm ERR! code ENOENT"
- "gyp ERR! stack Error: ENOENT"

**Solutions:**

**Clear npm cache:**
```powershell
npm cache clean --force
```

**Delete node_modules and package-lock.json:**
```powershell
rm -rf node_modules
rm package-lock.json
npm install
```

**Use legacy peer deps:**
```powershell
npm install --legacy-peer-deps
```

**Update npm:**
```powershell
npm install -g npm@latest
```

**Prompt for Claude:**
```
Claude, npm install is failing for GMAO 2.0 React app.
Error: [paste error]
package.json: [paste package.json]
Help me fix npm installation.
```

---

### Issue 10: React App Won't Start

**Symptoms:**
- "Port 3000 is already in use"
- Build fails
- White screen

**Solutions:**

**Port already in use:**
```powershell
# Find process using port 3000
netstat -ano | findstr :3000
# Kill it
taskkill /PID <process-id> /F

# Or use different port
set PORT=3001 && npm start
```

**Clear React cache:**
```powershell
rm -rf node_modules/.cache
npm start
```

**Environment variables missing:**
```env
# Create .env file
REACT_APP_API_URL=http://localhost:5000
REACT_APP_ENV=development
```

**Prompt for Claude:**
```
Claude, React app won't start for GMAO 2.0.
Error: [paste error]
package.json scripts: [paste scripts section]
Help me fix React startup.
```

---

### Issue 11: API Calls Failing from React

**Symptoms:**
- Network error in browser console
- 404 or 500 errors
- CORS errors

**Solutions:**

**Check API is running:**
```powershell
# Test API endpoint
curl http://localhost:5000/api/health
```

**Check Axios configuration:**
```typescript
// api.ts
import axios from 'axios';

const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add auth token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Handle errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Redirect to login
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export default api;
```

**Check CORS on API side** (see Issue 8)

**Prompt for Claude:**
```
Claude, API calls failing from React in GMAO 2.0.
Error: [paste browser console error]
API endpoint: [URL]
Request: [paste request details]
Response: [paste response if any]
Help me debug API integration.
```

---

## 🐍 PYTHON/AI SERVICE ISSUES

### Issue 12: pip install Fails

**Symptoms:**
- "Permission denied"
- "Could not find a version"

**Solutions:**

**Use virtual environment:**
```powershell
# Create virtual environment
python -m venv venv

# Activate it
.\venv\Scripts\Activate.ps1

# Install packages
pip install -r requirements.txt
```

**Upgrade pip:**
```powershell
python -m pip install --upgrade pip
```

**Install with --user flag:**
```powershell
pip install --user package-name
```

**Prompt for Claude:**
```
Claude, pip install failing for GMAO 2.0 AI service.
Error: [paste error]
requirements.txt: [paste contents]
Python version: [paste version]
Help me fix Python package installation.
```

---

### Issue 13: ML Model Won't Load

**Symptoms:**
- "FileNotFoundError"
- "Invalid model file"
- Prediction errors

**Solutions:**

**Check model file path:**
```python
import os
from pathlib import Path

# Use absolute path
MODEL_PATH = Path(__file__).parent / 'data' / 'models' / 'lstm_model.h5'

# Check if exists
if not MODEL_PATH.exists():
    raise FileNotFoundError(f"Model not found: {MODEL_PATH}")

# Load model
model = tf.keras.models.load_model(MODEL_PATH)
```

**Verify model format:**
```python
# TensorFlow SavedModel format
model.save('models/my_model')  # Saves as directory
model = tf.keras.models.load_model('models/my_model')

# HDF5 format
model.save('models/my_model.h5')
model = tf.keras.models.load_model('models/my_model.h5')

# Pickle for sklearn models
import pickle
with open('models/model.pkl', 'wb') as f:
    pickle.dump(model, f)
with open('models/model.pkl', 'rb') as f:
    model = pickle.load(f)
```

**Prompt for Claude:**
```
Claude, ML model won't load in GMAO 2.0 AI service.
Error: [paste error]
Model save code: [paste code]
Model load code: [paste code]
Help me fix model loading.
```

---

## 🔐 AUTHENTICATION ISSUES

### Issue 14: JWT Token Invalid

**Symptoms:**
- "Invalid token"
- "Token expired"
- 401 Unauthorized

**Solutions:**

**Check token generation:**
```csharp
var tokenHandler = new JwtSecurityTokenHandler();
var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"]);
var tokenDescriptor = new SecurityTokenDescriptor
{
    Subject = new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    }),
    Expires = DateTime.UtcNow.AddHours(24),
    SigningCredentials = new SigningCredentials(
        new SymmetricSecurityKey(key),
        SecurityAlgorithms.HmacSha256Signature)
};
var token = tokenHandler.CreateToken(tokenDescriptor);
return tokenHandler.WriteToken(token);
```

**Check token validation:**
```csharp
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Secret"])),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // No grace period
    };
});
```

**Check secret key matches** in all services

**Prompt for Claude:**
```
Claude, JWT authentication not working in GMAO 2.0.
Error: [paste error]
Token generation code: [paste code]
Token validation config: [paste config]
Help me fix JWT authentication.
```

---

## 💾 DATABASE ISSUES

### Issue 15: Migration Creates Wrong Schema

**Symptoms:**
- Tables not created
- Wrong column types
- Missing relationships

**Solutions:**

**Review entity configuration:**
```csharp
public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipment");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.SerialNumber)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.HasIndex(e => e.SerialNumber)
            .IsUnique();
            
        builder.HasOne(e => e.Location)
            .WithMany(l => l.Equipment)
            .HasForeignKey(e => e.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

**Apply configuration:**
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
    // Or apply all configurations
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
}
```

**Remove and recreate migration:**
```powershell
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Prompt for Claude:**
```
Claude, EF migration created wrong schema in GMAO 2.0.
Entity: [paste entity code]
Expected schema: [describe expected]
Actual schema: [describe actual]
Help me fix entity configuration.
```

---

### Issue 16: Slow Database Queries

**Symptoms:**
- API takes too long to respond
- Timeout errors
- High CPU on database

**Solutions:**

**Add indexes:**
```csharp
builder.HasIndex(e => e.SerialNumber);
builder.HasIndex(e => e.CreatedAt);
builder.HasIndex(e => new { e.TenantId, e.Status });
```

**Use pagination:**
```csharp
public async Task<PagedResult<Equipment>> GetAllAsync(
    int pageNumber, int pageSize)
{
    var query = _context.Equipment.AsQueryable();
    
    var totalCount = await query.CountAsync();
    
    var items = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
    
    return new PagedResult<Equipment>
    {
        Items = items,
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };
}
```

**Use Select to get only needed fields:**
```csharp
// Instead of:
var equipment = await _context.Equipment.ToListAsync();

// Use projection:
var equipment = await _context.Equipment
    .Select(e => new EquipmentDto
    {
        Id = e.Id,
        Name = e.Name,
        Status = e.Status
    })
    .ToListAsync();
```

**Enable query logging:**
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder
        .UseSqlServer(connectionString)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors();
}
```

**Prompt for Claude:**
```
Claude, database queries are slow in GMAO 2.0.
Query: [paste LINQ query]
Execution time: [time]
Table size: [row count]
Help me optimize this query.
```

---

## 🔄 KUBERNETES ISSUES

### Issue 17: Pod Won't Start

**Symptoms:**
- Pod status: CrashLoopBackOff
- Pod status: ImagePullBackOff

**Solutions:**

**Check pod logs:**
```powershell
kubectl logs <pod-name>
kubectl logs <pod-name> --previous  # Previous instance logs
```

**Describe pod for events:**
```powershell
kubectl describe pod <pod-name>
```

**Common fixes:**

**ImagePullBackOff:**
```yaml
# Check image name and tag
image: ghcr.io/your-username/gmao-identity:latest

# For private registry, create secret:
kubectl create secret docker-registry regcred \
  --docker-server=<your-registry> \
  --docker-username=<username> \
  --docker-password=<password>

# Reference in pod spec:
imagePullSecrets:
- name: regcred
```

**CrashLoopBackOff:**
```powershell
# Usually application error
# Check logs for root cause
kubectl logs <pod-name>

# Check if environment variables are set
kubectl exec <pod-name> -- env

# Check if config/secrets exist
kubectl get configmap
kubectl get secret
```

**Prompt for Claude:**
```
Claude, Kubernetes pod won't start for GMAO 2.0.
Pod name: [name]
Status: [status]
Events: [paste kubectl describe output]
Logs: [paste kubectl logs output]
Help me fix pod startup.
```

---

## 🐛 COMMON LOGIC ERRORS

### Issue 18: Null Reference Exception

**Solutions:**

**Use null-conditional operators:**
```csharp
// Instead of:
var name = user.Profile.Name;

// Use:
var name = user?.Profile?.Name;

// With default value:
var name = user?.Profile?.Name ?? "Unknown";
```

**Use null-coalescing assignment:**
```csharp
// Initialize if null
_repository ??= new Repository();
```

**Check before accessing:**
```csharp
if (equipment != null && equipment.Location != null)
{
    var location = equipment.Location.Name;
}
```

**Enable nullable reference types:**
```xml
<PropertyGroup>
  <Nullable>enable</Nullable>
</PropertyGroup>
```

---

### Issue 19: Async/Await Deadlock

**Symptoms:**
- Application hangs
- UI freezes
- No error message

**Solutions:**

**Always use async all the way:**
```csharp
// DON'T: Mix sync and async
public void ProcessEquipment()
{
    var equipment = GetEquipmentAsync().Result; // DEADLOCK!
}

// DO: Use async all the way
public async Task ProcessEquipmentAsync()
{
    var equipment = await GetEquipmentAsync();
}
```

**Use ConfigureAwait(false) in libraries:**
```csharp
public async Task<Equipment> GetAsync(int id)
{
    return await _repository
        .GetByIdAsync(id)
        .ConfigureAwait(false);
}
```

---

## 📞 STILL STUCK?

### Emergency Debugging Template

**Copy this and send to Claude:**

```
🆘 URGENT HELP NEEDED - GMAO 2.0

**What I'm trying to do:**
[Describe your goal clearly]

**What happens:**
[Describe actual behavior]

**What should happen:**
[Describe expected behavior]

**Error message:**
```
[Paste COMPLETE error message with stack trace]
```

**My code:**
```[language]
[Paste relevant code]
```

**Configuration:**
```
[Paste relevant configuration]
```

**What I've tried:**
1. [Attempt 1 - result]
2. [Attempt 2 - result]
3. [Attempt 3 - result]

**Environment:**
- OS: [Windows 10/11]
- .NET Version: [version]
- Docker Version: [version]
- Other relevant info: [info]

**Service:** [which microservice]
**Phase:** [Week X, implementing Feature Y]

Claude, please help me debug this step-by-step.
What's the root cause and how do I fix it?
```

---

## 💡 PREVENTION TIPS

### Prevent Issues Before They Happen

1. **Commit frequently** - Small commits are easier to debug
2. **Test locally** - Before pushing to Git
3. **Read error messages** - Completely, don't skim
4. **Check logs** - First thing when something breaks
5. **Use breakpoints** - Debug don't guess
6. **Keep dependencies updated** - But test after updates
7. **Document weird fixes** - You'll forget why you did it
8. **Use version control** - Can always rollback
9. **Test edge cases** - Null, empty, very large values
10. **Ask for help early** - Don't waste days stuck

---

## 🔍 DEBUGGING CHECKLIST

When something doesn't work:

- [ ] Read the error message completely
- [ ] Check logs (application, Docker, database)
- [ ] Verify all services are running
- [ ] Check network connectivity
- [ ] Verify configuration (connection strings, API keys)
- [ ] Test with Postman/curl first
- [ ] Check for recent changes (git diff)
- [ ] Google the exact error message
- [ ] Check Stack Overflow
- [ ] Ask Claude with complete context
- [ ] Take a break and come back
- [ ] Explain problem to someone (rubber duck debugging)

---

## 📚 ADDITIONAL RESOURCES

### Official Documentation
- .NET: https://learn.microsoft.com/dotnet
- React: https://react.dev
- Docker: https://docs.docker.com
- Kubernetes: https://kubernetes.io/docs

### Communities
- Stack Overflow
- Reddit r/dotnet, r/reactjs
- Discord: .NET, React, Docker communities
- GitHub Issues for specific libraries

### Tools
- Visual Studio Debugger
- Chrome DevTools
- Postman for API testing
- Docker Desktop logs
- SQL Server Profiler

---

**Remember:** Every error is a learning opportunity! 🎓

**Most issues can be solved by:**
1. Reading error messages carefully
2. Checking logs
3. Verifying configuration
4. Testing in isolation
5. Asking for help with complete context

**You've got this! Keep going! 💪**

---

*Troubleshooting Guide v1.0*
*Last Updated: February 9, 2026*
*For: Abderrahmen REKIK - GMAO 2.0 Project*
