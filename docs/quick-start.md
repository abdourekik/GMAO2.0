# GMAO 2.0 - QUICK START GUIDE
## Get Up and Running in 24 Hours!

**Welcome Abderrahmen! 👋**

This guide will help you get started immediately. Follow these steps in order.

---

## 🎯 YOUR FIRST 24 HOURS

### Hour 1-2: Read and Understand (9:00-11:00)

**✅ Tasks:**
1. Read the project PDF document completely
2. Read the Master Guide overview (first 20 pages)
3. Understand the big picture
4. Take notes on unclear concepts

**❓ Questions to answer:**
- What is GMAO?
- Why microservices?
- What will I build?
- What technologies will I use?

---

### Hour 3-4: Environment Setup (11:00-13:00)

**Install Development Tools (Windows):**

#### Step 1: Install Chocolatey Package Manager

Open **PowerShell as Administrator** and run:

```powershell
Set-ExecutionPolicy Bypass -Scope Process -Force
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072
iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))
```

#### Step 2: Install Core Tools

```powershell
# Install all tools at once
choco install dotnet-8.0-sdk nodejs-lts python311 git vscode docker-desktop -y

# Restart PowerShell after installation
```

#### Step 3: Verify Installations

```powershell
dotnet --version    # Should show 8.0.x
node --version      # Should show 20.x.x
python --version    # Should show 3.11.x
git --version
docker --version
```

**⚠️ Important:** Restart your computer after Docker Desktop installation!

---

### Hour 5-6: IDE Setup (14:00-16:00)

#### Install Visual Studio 2022 Community

```powershell
choco install visualstudio2022community -y
```

**During installation, select:**
- ASP.NET and web development
- .NET desktop development
- Data storage and processing

#### Install VS Code Extensions

```powershell
code --install-extension ms-dotnettools.csharp
code --install-extension ms-python.python
code --install-extension dbaeumer.vscode-eslint
code --install-extension esbenp.prettier-vscode
code --install-extension ms-azuretools.vscode-docker
```

#### Install Additional Tools

```powershell
# SQL Server Management Studio
choco install sql-server-management-studio -y

# Postman for API testing
choco install postman -y
```

---

### Hour 7-8: Create Project Structure (16:00-18:00)

#### Step 1: Create GitHub Repository

1. Go to https://github.com
2. Create new repository: **GMAO-2.0**
3. Make it private initially
4. Don't initialize with README (we'll add it)

#### Step 2: Clone and Setup Local Project

```powershell
# Create project directory
mkdir C:\Projects\GMAO2.0
cd C:\Projects\GMAO2.0

# Initialize git
git init
git config user.name "Abderrahmen REKIK"
git config user.email "your.email@example.com"

# Connect to GitHub
git remote add origin https://github.com/YOUR_USERNAME/GMAO-2.0.git
```

#### Step 3: Use Claude to Create Structure

**Copy this prompt to Claude:**

```
Claude, I'm starting GMAO 2.0 project. Create PowerShell script to:
1. Create complete folder structure for 12 microservices
2. Initialize .NET solution
3. Create .gitignore for .NET, React, Python
4. Create README.md with project overview

Project structure should follow Clean Architecture.
Include these services:
- Identity Service
- Equipment Service
- WorkOrder Service
- Inventory Service
- Planning Service
- Analytics Service
- Tenant Service
- Billing Service
- Notification Service
- Document Service
- Integration Service
- Audit Service
```

---

## ☕ BREAK TIME! (You've worked 8 hours)

**What you've accomplished:**
- ✅ All development tools installed
- ✅ IDEs configured
- ✅ Project repository created
- ✅ Basic structure ready

**Tomorrow you'll start coding!** 🚀

---

## 📅 DAY 2: Docker & Database Setup

### Morning (9:00-12:00): Docker Setup

#### Step 1: Start Docker Desktop

Make sure Docker Desktop is running (check system tray icon).

#### Step 2: Create docker-compose.yml

**Use this prompt with Claude:**

```
Claude, create docker-compose.yml for GMAO 2.0 development environment:
- SQL Server 2022
- MongoDB
- Redis
- RabbitMQ
- PostgreSQL
- ElasticSearch + Kibana
- Prometheus + Grafana

Include:
- Proper networks
- Persistent volumes
- Environment variables
- Health checks
- Port mappings

Save to: C:\Projects\GMAO2.0\infrastructure\docker-compose.yml
```

#### Step 3: Start Infrastructure

```powershell
cd C:\Projects\GMAO2.0\infrastructure
docker-compose up -d
```

**Verify services are running:**

```powershell
docker ps
```

You should see all containers running!

### Afternoon (14:00-17:00): First Microservice

#### Create Identity Service

**Use this prompt with Claude:**

```
Claude, create Identity Service for GMAO 2.0:
- Clean Architecture structure
- User registration endpoint
- User login endpoint (JWT)
- Token refresh endpoint
- Basic role management
- Entity Framework Core with SQL Server
- FluentValidation
- MediatR for CQRS
- Complete Program.cs with all configurations

Save to: C:\Projects\GMAO2.0\src\Services\Identity\
```

#### Run Identity Service

```powershell
cd C:\Projects\GMAO2.0\src\Services\Identity\API
dotnet run
```

Open browser: http://localhost:5000/swagger

**🎉 Congratulations! You have your first microservice running!**

---

## 📅 DAY 3: Frontend Setup

### Create React Application

```powershell
cd C:\Projects\GMAO2.0\src\WebApps
npx create-react-app gmao-web --template typescript
cd gmao-web
```

### Install Dependencies

**Use this prompt with Claude:**

```
Claude, give me package.json with all dependencies for GMAO 2.0 frontend:
- React 18
- TypeScript
- Redux Toolkit
- React Query
- React Router
- Material-UI
- Axios
- Formik
- Yup
- Chart.js

Include scripts for development and production.
```

### Create Basic Layout

**Use this prompt with Claude:**

```
Claude, create basic React app structure for GMAO 2.0:
- App.tsx with routing
- Login page component
- Dashboard layout
- Redux store configuration
- API client with Axios
- Authentication context
- Private route component

TypeScript with proper types.
```

---

## 🎯 WEEK 1 GOALS CHECKLIST

By end of Week 1, you should have:

- [ ] All tools installed and verified
- [ ] Docker infrastructure running
- [ ] Git repository set up
- [ ] Project structure created
- [ ] Identity Service working
- [ ] React app started
- [ ] First API call from React to backend
- [ ] Basic authentication flow working

---

## 📋 DAILY ROUTINE (Starting Week 2)

### Every Morning (9:00-9:30)

1. **Open Claude and say:**
```
Good morning Claude! I'm working on GMAO 2.0.
Today's date is [date].
I'm in Week [X], Day [Y].
According to the master plan, I should work on: [feature/task].
Give me detailed implementation plan for today.
```

2. **Start Docker services:**
```powershell
cd C:\Projects\GMAO2.0\infrastructure
docker-compose start
```

3. **Review yesterday's code**

### During Work (9:30-17:00)

**When you start implementing a feature:**
```
Claude, I'm implementing [feature] in GMAO 2.0.
Requirements: [paste requirements]
Give me complete implementation with:
- Step-by-step plan
- Code for each step
- Tests
- Documentation
```

**When you get stuck:**
```
Claude, I'm stuck on [problem].
Error: [paste error]
Code: [paste code]
Help me debug this.
```

**Before committing code:**
```
Claude, review this code:
[paste code]

Check for:
- Best practices
- Security issues
- Performance problems
- Missing error handling
```

### Every Evening (17:00-17:30)

1. **Commit your work:**
```powershell
git add .
git commit -m "feat(service): description of changes"
git push origin develop
```

2. **Update progress:**
```
Claude, create progress report for today:
Completed: [list tasks]
Challenges: [list challenges]
Tomorrow: [list planned tasks]
```

3. **Stop Docker services:**
```powershell
docker-compose stop
```

---

## 🆘 WHEN THINGS GO WRONG

### Docker Issues

**Containers won't start:**
```powershell
docker-compose down
docker system prune -a --volumes
docker-compose up -d
```

**Use this prompt:**
```
Claude, my Docker container [name] won't start.
Error: [paste error from docker logs]
Help me fix this.
```

### Build Errors

**Use this prompt:**
```
Claude, I'm getting build error in [project]:
[paste full error message]
[paste relevant code]
Help me fix this compilation error.
```

### Database Issues

**Use this prompt:**
```
Claude, I'm having database issue in GMAO 2.0:
Service: [service name]
Error: [paste error]
Connection string: [paste connection string]
Help me debug this.
```

### API Not Responding

**Check these:**
1. Is the service running? `docker ps`
2. Check logs: `docker logs [container-name]`
3. Is the port correct?
4. Is API Gateway routing correct?

**Use this prompt:**
```
Claude, my [service] API is not responding.
Expected: [what should work]
Actual: [what happens]
Error: [any errors]
Configuration: [paste relevant config]
Help me debug.
```

---

## 💡 PRODUCTIVITY TIPS

### 1. Use Code Snippets

Create snippets for common patterns:
- CQRS Command
- CQRS Query
- API Controller
- Entity with audit fields
- Repository interface

**Ask Claude:**
```
Claude, create VS Code snippet for CQRS Command handler in GMAO 2.0.
```

### 2. Keyboard Shortcuts

**VS Code:**
- `Ctrl + Shift + P` - Command Palette
- `Ctrl + P` - Quick file open
- `Ctrl + /` - Toggle comment
- `F12` - Go to definition
- `Alt + F12` - Peek definition

**Visual Studio:**
- `Ctrl + .` - Quick actions
- `F5` - Start debugging
- `Ctrl + Shift + B` - Build
- `Ctrl + K, Ctrl + C` - Comment
- `Ctrl + K, Ctrl + U` - Uncomment

### 3. Git Workflow

**Feature branch workflow:**
```powershell
# Start new feature
git checkout -b feature/equipment-crud

# Work and commit frequently
git add .
git commit -m "feat(equipment): add CRUD operations"

# Push to remote
git push origin feature/equipment-crud

# Merge when done
git checkout develop
git merge feature/equipment-crud
git push origin develop
```

### 4. Stay Organized

**File naming convention:**
- `[Entity]Command.cs` - Command
- `[Entity]CommandHandler.cs` - Handler
- `[Entity]Query.cs` - Query
- `[Entity]QueryHandler.cs` - Handler
- `[Entity]Dto.cs` - DTO
- `[Entity]Validator.cs` - Validator
- `[Entity]Controller.cs` - Controller

### 5. Time Management

**Pomodoro Technique:**
- 25 minutes focused work
- 5 minutes break
- After 4 pomodoros, 15-30 minutes break

**Use this schedule:**
- 9:00-10:30: Implementation (3 pomodoros)
- 10:30-10:45: Break
- 10:45-12:15: Implementation (3 pomodoros)
- 12:15-14:00: Lunch
- 14:00-15:30: Implementation (3 pomodoros)
- 15:30-15:45: Break
- 15:45-17:15: Testing & Documentation (3 pomodoros)
- 17:15-17:30: Review and planning

---

## 📞 GET HELP FROM CLAUDE

### For Planning

```
Claude, help me plan this week for GMAO 2.0.
I'm in Week [X].
According to master plan: [paste week objectives]
Break this down into daily tasks with time estimates.
```

### For Implementation

```
Claude, implement [feature] for GMAO 2.0:
- Complete code
- Following Clean Architecture
- With unit tests
- With API documentation
Step-by-step implementation.
```

### For Learning

```
Claude, I need to understand [concept] for GMAO 2.0.
Explain:
- What it is
- Why we use it
- How to implement it
- Example in our project context
```

### For Debugging

```
Claude, debug this issue:
Error: [paste error]
Code: [paste code]
Expected: [what should happen]
Actual: [what happens]
Provide root cause and fix.
```

### For Review

```
Claude, review my implementation of [feature]:
[paste code]

Check for:
- Design patterns
- Best practices
- Security
- Performance
- Testability
```

---

## 🎯 SUCCESS METRICS

Track your progress:

### Technical Metrics
- [ ] Services completed: ___/12
- [ ] API endpoints: ___/100+
- [ ] Unit tests: ___/500+
- [ ] Code coverage: ___%
- [ ] ML models: ___/5

### Learning Metrics
- [ ] New technologies learned: ____
- [ ] Design patterns applied: ____
- [ ] Problems solved: ____
- [ ] Code reviews done: ____

### Project Metrics
- [ ] Weeks completed: ___/26
- [ ] Features completed: ___%
- [ ] Documentation: ___%
- [ ] Tests passing: ___%

---

## 🎓 LEARNING RESOURCES

### Recommended Reading (1 hour/day)

**Week 1-4:**
- Clean Architecture by Robert C. Martin
- Microservices patterns online

**Week 5-8:**
- Domain-Driven Design basics
- CQRS pattern articles

**Week 9-12:**
- Machine Learning crash course
- TensorFlow tutorials

**Week 13-16:**
- Multi-tenant architecture patterns
- SaaS best practices

**Week 17-20:**
- Kubernetes in Action
- Docker deep dive

### YouTube Channels

- Tim Corey (C# and .NET)
- Fireship (Quick tech concepts)
- Traversy Media (Web development)
- Tech With Tim (Python & ML)
- FreeCodeCamp (Complete courses)

### Documentation

- https://learn.microsoft.com/dotnet
- https://react.dev
- https://www.tensorflow.org
- https://kubernetes.io/docs

---

## 🎉 CELEBRATE MILESTONES!

**After each milestone:**

1. **Demo to someone** (friend, family, mentor)
2. **Write a blog post** (LinkedIn article)
3. **Update your resume**
4. **Take screenshots** for documentation
5. **Commit and tag release**

```powershell
git tag -a v0.1.0 -m "Milestone: First microservice"
git push origin --tags
```

---

## ✅ READY TO START!

### Your First Prompt to Claude

**Right now, copy and paste this:**

```
Hi Claude! I'm Abderrahmen REKIK, working on GMAO 2.0 project.

I've completed reading the Quick Start Guide and Master Guide.

I'm ready to start with Day 1, Hour 1-2: Environment Setup.

Please guide me through installing Chocolatey and all development tools on Windows.

Give me:
1. Exact PowerShell commands
2. What to expect after each command
3. How to verify each installation
4. What to do if something goes wrong

Let's begin!
```

---

## 📞 NEED IMMEDIATE HELP?

**Copy this template:**

```
🆘 HELP NEEDED - GMAO 2.0

**Issue:** [describe problem]
**What I'm trying to do:** [goal]
**What I tried:** [your attempts]
**Error:** [paste error if any]
**Code:** [paste relevant code]

Claude, please help me solve this step-by-step.
```

---

## 🚀 YOU'VE GOT THIS!

Remember:
- 💪 Stay consistent
- 📚 Learn every day
- 🐛 Debug patiently
- 📝 Document everything
- 🎯 Focus on one task at a time
- 🤝 Ask for help when needed
- 🎉 Celebrate small wins

**Your journey starts NOW! 🌟**

---

*Quick Start Guide v1.0*
*Created: February 9, 2026*
*For: Abderrahmen REKIK*
*Project: GMAO 2.0*

**Next Steps:**
1. ✅ Read this guide (done!)
2. 📥 Install tools (use prompts provided)
3. 🏗️ Create project structure (use Claude)
4. 💻 Start coding (Day 2)
5. 🚀 Deploy first service (Day 3)

**Let's build something AMAZING! 🎯**
