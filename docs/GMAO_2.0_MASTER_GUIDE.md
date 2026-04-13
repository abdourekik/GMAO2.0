# GMAO 2.0 - MASTER PROJECT GUIDE
## Complete 6-Month Implementation Roadmap

**Student:** Wassim BEN AMOR  
**Supervisor:** M. Fahmi KALLEL  
**Company:** EDI Solutions - Sfax  
**Duration:** 26 weeks (February - August 2026)

---

## 📋 PROJECT OVERVIEW

### What You're Building
An intelligent maintenance management platform with:
- **12+ Microservices** architecture
- **AI/ML predictive maintenance** (95%+ accuracy)
- **SaaS multi-tenant** capabilities
- **Advanced analytics** (100+ KPIs)
- **Smart scheduling** optimization
- **ERP integrations**

### Expected Impact
- 80% reduction in unexpected breakdowns
- 40% productivity increase
- 30% cost reduction
- 35% equipment availability improvement

---

## 🎯 HOW TO USE THIS GUIDE WITH CLAUDE

### Daily Workflow Instructions

**Copy and use these prompts when working with me:**

1. **Starting a new phase:**
   ```
   Claude, I'm starting Phase [X] of my GMAO 2.0 project. 
   According to the master guide, I need to [specific task].
   Please provide step-by-step instructions with all commands and code.
   ```

2. **When stuck:**
   ```
   Claude, I'm working on [specific feature] in GMAO 2.0.
   I'm getting this error: [paste error].
   My current code is: [paste code].
   Please help me debug and fix this.
   ```

3. **Implementing a feature:**
   ```
   Claude, I need to implement [feature name] for GMAO 2.0.
   According to the project specs: [paste relevant spec].
   Give me complete code with Clean Architecture and CQRS pattern.
   ```

4. **Architecture questions:**
   ```
   Claude, for the GMAO 2.0 microservices architecture,
   how should I structure [specific service]?
   Include folder structure, files, and interfaces.
   ```

5. **DevOps setup:**
   ```
   Claude, I need to set up [Docker/Kubernetes/CI-CD] for GMAO 2.0.
   Give me complete configuration files and deployment steps.
   ```

---

## 📅 COMPLETE 26-WEEK TIMELINE

### PHASE 1: Foundation (Weeks 1-8) ✅

#### Week 1-2: Development Environment Setup

**Tasks:**
1. Install all required software
2. Set up version control
3. Create project structure
4. Configure development tools

**Detailed Steps:**

##### Day 1: Core Development Tools

**Windows Setup:**
```bash
# Install Chocolatey (Package Manager)
# Run PowerShell as Administrator:
Set-ExecutionPolicy Bypass -Scope Process -Force
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072
iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Install .NET 8 SDK
choco install dotnet-8.0-sdk -y

# Install Node.js 20 LTS
choco install nodejs-lts -y

# Install Python 3.11
choco install python311 -y

# Install Docker Desktop
choco install docker-desktop -y

# Install Git
choco install git -y

# Install Visual Studio Code
choco install vscode -y

# Restart your computer
```

**Verify installations:**
```bash
dotnet --version  # Should show 8.0.x
node --version    # Should show 20.x.x
npm --version
python --version  # Should show 3.11.x
git --version
docker --version
```

##### Day 2: IDEs and Tools

```bash
# Install Visual Studio 2022 Community
choco install visualstudio2022community -y

# Install VS Code Extensions
code --install-extension ms-dotnettools.csharp
code --install-extension ms-python.python
code --install-extension dbaeumer.vscode-eslint
code --install-extension esbenp.prettier-vscode
code --install-extension ms-azuretools.vscode-docker
code --install-extension humao.rest-client

# Install Postman
choco install postman -y

# Install SQL Server 2022 Developer Edition
choco install sql-server-2022 -y

# Install SQL Server Management Studio (SSMS)
choco install sql-server-management-studio -y

# Install MongoDB Community
choco install mongodb -y

# Install Redis
choco install redis-64 -y
```

##### Day 3: Create GitHub Repository and Project Structure

```bash
# Create project root directory
mkdir C:\Projects\GMAO2.0
cd C:\Projects\GMAO2.0

# Initialize Git
git init
git config user.name "Wassim BEN AMOR"
git config user.email "your.email@example.com"

# Create .gitignore
```

**Prompt for me:**
```
Claude, generate a comprehensive .gitignore file for a .NET 8 + React + Python project
with Docker, including all necessary exclusions.
```

##### Day 4-5: Create Solution Structure

```bash
# Create .NET solution and projects
dotnet new sln -n GMAO2.0

# Create folder structure
mkdir src
mkdir src\Services
mkdir src\ApiGateway
mkdir src\BuildingBlocks
mkdir src\WebApps
mkdir tests
mkdir docs
mkdir scripts
mkdir infrastructure

# Navigate to services
cd src\Services
```

**Prompt for me:**
```
Claude, I need to create the complete folder structure for GMAO 2.0 with 12 microservices.
Generate PowerShell script to create all folders and initialize .NET projects with
Clean Architecture pattern.
```

#### Week 3-4: Core Infrastructure Setup

**Tasks:**
1. Docker configuration
2. Database setup
3. API Gateway implementation
4. Service discovery
5. Message broker configuration

##### Docker Setup

**Create docker-compose.yml:**

**Prompt for me:**
```
Claude, create a comprehensive docker-compose.yml for GMAO 2.0 including:
- SQL Server
- MongoDB
- Redis
- RabbitMQ
- ElasticSearch
- Kibana
- PostgreSQL
- Prometheus
- Grafana
All with proper networking, volumes, and environment variables.
```

##### Database Configuration

**SQL Server Setup:**
```sql
-- Create databases for each microservice
CREATE DATABASE GMAO_Identity;
CREATE DATABASE GMAO_Equipment;
CREATE DATABASE GMAO_WorkOrder;
CREATE DATABASE GMAO_Inventory;
CREATE DATABASE GMAO_Planning;
CREATE DATABASE GMAO_Analytics;
CREATE DATABASE GMAO_Tenant;
CREATE DATABASE GMAO_Billing;
CREATE DATABASE GMAO_Notification;
CREATE DATABASE GMAO_Document;
CREATE DATABASE GMAO_Integration;
CREATE DATABASE GMAO_Audit;
```

**Prompt for me:**
```
Claude, generate Entity Framework Core DbContext, entities, and migrations
for the Equipment microservice with:
- Equipment table (Id, Name, SerialNumber, Type, Location, InstallationDate, etc.)
- MaintenanceHistory table
- Sensors table
- Including audit fields (CreatedAt, CreatedBy, UpdatedAt, UpdatedBy)
Use Clean Architecture and Domain-Driven Design patterns.
```

#### Week 5-6: API Gateway Implementation

**Create YARP API Gateway:**

**Prompt for me:**
```
Claude, create a complete YARP API Gateway for GMAO 2.0 with:
- Route configuration for 12 microservices
- JWT authentication
- Rate limiting
- CORS policy
- Request/response logging
- Health checks
- Swagger UI aggregation
Include all configuration files and Program.cs.
```

#### Week 7-8: First Microservice (Identity Service)

**Create Identity Service:**

**Prompt for me:**
```
Claude, create a complete Identity microservice for GMAO 2.0 with:
- Clean Architecture (Domain, Application, Infrastructure, API layers)
- CQRS pattern with MediatR
- JWT token generation
- Refresh token mechanism
- User registration and authentication
- Role-based authorization
- Multi-tenant support
- Password hashing with BCrypt
Include all layers, DTOs, validators, and API endpoints.
```

---

### PHASE 2: Core GMAO Services (Weeks 9-12) 🔨

#### Week 9: Equipment Management Service

**Prompt for me:**
```
Claude, create Equipment Management microservice with:
- Equipment CRUD operations
- Equipment categories and types
- Location management
- Criticality scoring
- Maintenance history tracking
- Equipment hierarchy (parent-child relationships)
- File attachments support
- Full-text search with ElasticSearch
Use Clean Architecture, CQRS, and Repository pattern.
Include all commands, queries, handlers, and validators.
```

#### Week 10: Work Order Service

**Prompt for me:**
```
Claude, create Work Order Management microservice with:
- Work order lifecycle (Created, Assigned, InProgress, Completed, Cancelled)
- Task management
- Checklist system
- Time tracking
- Parts/materials consumption
- Photo capture and annotation
- Priority and urgency handling
- SLA tracking
- Work order templates
- Integration events for other services
Complete implementation with CQRS and event sourcing.
```

#### Week 11: Inventory Service

**Prompt for me:**
```
Claude, create Inventory Management microservice with:
- Spare parts management
- Stock levels and reorder points
- Warehouses and locations
- Stock movements (In, Out, Transfer, Adjustment)
- Supplier management
- Purchase orders
- Barcode/QR code support
- Stock valuation (FIFO, LIFO, Average)
- Low stock alerts
- Integration with Work Order service for parts consumption
```

#### Week 12: Planning Service Foundation

**Prompt for me:**
```
Claude, create Planning Service foundation with:
- Preventive maintenance schedules
- Calendar management
- Resource allocation (technicians, tools)
- Work order scheduling
- Maintenance plans (time-based, counter-based, condition-based)
- Recurring schedules with cron expressions
- Technician skills matrix
- Availability management
Database schema and basic CRUD operations.
```

---

### PHASE 3: AI/ML & Advanced Features (Weeks 13-16) 🤖

#### Week 13-14: AI Service Setup

**Create Python FastAPI AI Service:**

**Prompt for me:**
```
Claude, create a complete Python FastAPI AI service for GMAO 2.0 with:
- Project structure (routers, models, services, utils)
- Environment setup (requirements.txt, venv)
- Database connections (PostgreSQL for ML data)
- Model serving infrastructure
- API endpoints structure
- Docker configuration
- Health check endpoints
Include setup instructions and folder structure.
```

**ML Models Development:**

**Prompt for me:**
```
Claude, create predictive maintenance ML model using LSTM for GMAO 2.0:
- Data preprocessing pipeline
- Feature engineering (rolling windows, lag features)
- LSTM model architecture with TensorFlow/Keras
- Training script with hyperparameter tuning
- Model evaluation (RMSE, MAE, Accuracy)
- Model serialization and loading
- Prediction API endpoint
Include complete Python code with comments.
```

**Anomaly Detection:**

**Prompt for me:**
```
Claude, create anomaly detection system using Isolation Forest:
- Real-time sensor data processing
- Feature scaling and normalization
- Isolation Forest model implementation
- Threshold tuning
- Anomaly scoring API
- Alert generation logic
Complete implementation with Scikit-learn.
```

**RUL (Remaining Useful Life) Prediction:**

**Prompt for me:**
```
Claude, create RUL prediction model using:
- Survival analysis with Weibull distribution
- Prophet for time series forecasting
- Feature importance analysis
- Confidence intervals
- API endpoints for RUL prediction
- Visualization data generation
```

#### Week 15: Advanced Scheduling Optimization

**Genetic Algorithm for Scheduling:**

**Prompt for me:**
```
Claude, implement genetic algorithm for work order scheduling optimization:
- Chromosome representation (work order assignments)
- Fitness function (multi-objective: minimize time, cost, maximize satisfaction)
- Genetic operators (selection, crossover, mutation)
- Constraint handling (skills, availability, SLA)
- Integration with Planning Service API
Python implementation with DEAP library or custom GA.
```

#### Week 16: Analytics and BI Service

**Prompt for me:**
```
Claude, create Analytics microservice for GMAO 2.0 with:
- KPI calculation engine (MTBF, MTTR, OEE, Availability, etc.)
- Time-series data aggregation
- Dashboard data endpoints
- Export functionality (PDF, Excel)
- Power BI integration preparation
- Real-time metrics with SignalR
- Historical trend analysis
- Pareto analysis implementation
C# with Dapper for high-performance queries.
```

---

### PHASE 4: SaaS Multi-Tenant (Weeks 17-20) 🏢

#### Week 17: Tenant Management Service

**Prompt for me:**
```
Claude, create Tenant Management microservice with:
- Tenant registration and onboarding
- Subscription plans (Basic, Pro, Enterprise)
- Feature flags per plan
- Tenant isolation strategy (separate databases vs shared with tenant_id)
- Tenant configuration storage
- Custom domain management
- Whitelabel settings (logo, colors, branding)
- Tenant activation/deactivation
- Usage tracking per tenant
Complete multi-tenant architecture implementation.
```

#### Week 18: Billing Service with Stripe

**Stripe Integration:**

**Prompt for me:**
```
Claude, create Billing microservice with Stripe integration:
- Stripe account setup instructions
- Customer creation in Stripe
- Subscription management (create, update, cancel)
- Payment method handling
- Webhook handling for payment events
- Invoice generation
- Usage-based billing (API calls, storage)
- Payment history tracking
- Automatic retry for failed payments
- Email notifications for billing events
Complete implementation with Stripe.NET SDK.
```

#### Week 19-20: ERP Integration Service

**Prompt for me:**
```
Claude, create Integration microservice for ERP connectors:
- Generic integration framework
- SAP connector (RFC/BAPI calls)
- Odoo connector (XML-RPC/REST API)
- Sage connector (REST API)
- Webhook system for event publishing
- Data mapping and transformation
- Error handling and retry logic
- Integration logs and monitoring
- Sync status tracking
Architectural pattern and implementation examples.
```

---

### PHASE 5: Advanced Features (Weeks 21-24) 🚀

#### Week 21: Workflow Engine

**Prompt for me:**
```
Claude, create BPMN 2.0 Workflow Engine using Elsa Workflows:
- Elsa Workflows setup and configuration
- Custom activities for GMAO processes
- Workflow designer integration (frontend)
- Workflow persistence (database)
- Workflow execution engine
- Long-running workflows support
- Workflow versioning
- Common workflow templates (approval, escalation, notification)
Complete implementation with examples.
```

#### Week 22: Document Management with OCR

**Prompt for me:**
```
Claude, create Document Management service with:
- File upload and storage (Azure Blob or local)
- Document metadata extraction
- OCR integration (Tesseract or Azure Computer Vision)
- PDF text extraction
- Document classification with ML
- Version control
- Full-text search (ElasticSearch)
- Document sharing and permissions
- Thumbnail generation
Complete implementation with file handling.
```

#### Week 23: NLP Chatbot with LangChain

**Prompt for me:**
```
Claude, create intelligent chatbot service using LangChain:
- LangChain setup with OpenAI/Azure OpenAI
- RAG (Retrieval Augmented Generation) system
- Knowledge base from GMAO documentation
- Vector database (Pinecone or Chroma)
- Conversation memory
- Intent classification
- Entity extraction
- Action execution (create work order, check status, etc.)
- WebSocket connection for real-time chat
Python FastAPI implementation with LangChain.
```

#### Week 24: Blockchain POC for Traceability

**Prompt for me:**
```
Claude, create blockchain POC for maintenance traceability:
- Hyperledger Fabric or Ethereum setup
- Smart contract for maintenance records
- Immutable audit trail
- Work order verification on blockchain
- Asset tokenization POC
- Integration with main system
- Simple blockchain explorer UI
Proof of concept implementation with documentation.
```

---

### PHASE 6: Testing, Security & Deployment (Weeks 25-26) 🔒

#### Week 25: Testing and Quality Assurance

**Unit Tests:**

**Prompt for me:**
```
Claude, create comprehensive unit tests for Equipment Service:
- xUnit test project setup
- Moq for mocking dependencies
- FluentAssertions for readable assertions
- Test fixtures and builders
- Tests for commands, queries, and domain logic
- Achieve 80%+ code coverage
Complete test suite with examples.
```

**Integration Tests:**

**Prompt for me:**
```
Claude, create integration tests using WebApplicationFactory:
- Test database setup (Testcontainers)
- API endpoint testing
- Database integration tests
- RabbitMQ integration tests
- End-to-end scenarios
Complete integration test suite.
```

**Load Testing:**

**Prompt for me:**
```
Claude, create load testing scripts using k6:
- Scenarios for common user workflows
- Stress testing configuration
- Performance benchmarks
- Results analysis scripts
```

**Security Implementation:**

**Prompt for me:**
```
Claude, implement security best practices:
- OWASP Top 10 protection
- SQL injection prevention
- XSS protection
- CSRF tokens
- Rate limiting per endpoint
- Input validation everywhere
- Secure password storage
- API key management
- Security headers configuration
- Penetration testing checklist
Complete security hardening guide.
```

#### Week 26: Production Deployment

**Kubernetes Deployment:**

**Prompt for me:**
```
Claude, create Kubernetes deployment configuration:
- Deployment YAML for each microservice
- Service definitions
- ConfigMaps and Secrets
- Ingress controller configuration
- Horizontal Pod Autoscaler (HPA)
- Resource limits and requests
- Liveness and readiness probes
- Persistent Volume Claims for databases
- Complete deployment script
Full Kubernetes manifests for GMAO 2.0.
```

**CI/CD Pipeline:**

**Prompt for me:**
```
Claude, create GitHub Actions CI/CD pipeline:
- Build workflow for .NET services
- Build workflow for React frontend
- Build workflow for Python AI service
- Docker image building and pushing
- Automated testing
- Code quality checks (SonarCloud)
- Deployment to Kubernetes
- Rollback strategy
Complete .github/workflows YAML files.
```

**Monitoring Setup:**

**Prompt for me:**
```
Claude, set up monitoring and observability:
- Prometheus configuration for metrics
- Grafana dashboards for microservices
- Application Insights integration
- Structured logging with Serilog
- Distributed tracing with OpenTelemetry
- Alert rules for critical issues
- Log aggregation with ELK stack
Complete monitoring stack setup.
```

---

## 🛠 TECHNOLOGY-SPECIFIC GUIDES

### Backend (.NET Core 8)

**Project Structure Template:**
```
GMAO.EquipmentService/
├── src/
│   ├── Domain/
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   ├── Events/
│   │   ├── Exceptions/
│   │   └── Interfaces/
│   ├── Application/
│   │   ├── Common/
│   │   │   ├── Interfaces/
│   │   │   ├── Models/
│   │   │   └── Behaviors/
│   │   ├── Equipment/
│   │   │   ├── Commands/
│   │   │   ├── Queries/
│   │   │   └── DTOs/
│   │   └── DependencyInjection.cs
│   ├── Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/
│   │   │   ├── Configurations/
│   │   │   └── Repositories/
│   │   ├── Services/
│   │   ├── External/
│   │   └── DependencyInjection.cs
│   └── API/
│       ├── Controllers/
│       ├── Filters/
│       ├── Middleware/
│       ├── appsettings.json
│       └── Program.cs
└── tests/
    ├── Domain.Tests/
    ├── Application.Tests/
    └── API.IntegrationTests/
```

**Prompt for specific implementations:**
```
Claude, implement [Feature] following this exact structure for GMAO 2.0.
```

### Frontend (React 18 + TypeScript)

**Project Structure:**
```
gmao-web/
├── public/
├── src/
│   ├── app/
│   │   ├── store.ts (Redux)
│   │   └── App.tsx
│   ├── features/
│   │   ├── equipment/
│   │   │   ├── components/
│   │   │   ├── pages/
│   │   │   ├── services/
│   │   │   ├── slices/
│   │   │   └── types/
│   │   ├── workOrders/
│   │   ├── inventory/
│   │   └── analytics/
│   ├── components/ (shared)
│   ├── hooks/
│   ├── utils/
│   ├── services/ (API client)
│   └── types/
├── package.json
└── tsconfig.json
```

**React Setup Prompt:**
```
Claude, create React frontend setup for GMAO 2.0:
- TypeScript configuration
- Redux Toolkit store setup
- React Query configuration
- Axios API client with interceptors
- Authentication HOC
- Private route component
- Layout components
- Theme configuration (Material-UI or Ant Design)
- package.json with all dependencies
Complete setup with folder structure.
```

### Python AI Service

**Project Structure:**
```
ai-service/
├── app/
│   ├── api/
│   │   ├── v1/
│   │   │   ├── endpoints/
│   │   │   └── dependencies.py
│   │   └── api.py
│   ├── core/
│   │   ├── config.py
│   │   └── security.py
│   ├── models/
│   │   ├── ml_models/
│   │   ├── schemas/
│   │   └── database.py
│   ├── services/
│   │   ├── prediction.py
│   │   ├── training.py
│   │   └── preprocessing.py
│   └── main.py
├── tests/
├── notebooks/ (Jupyter for experimentation)
├── data/
│   ├── raw/
│   ├── processed/
│   └── models/
├── requirements.txt
└── Dockerfile
```

**Python Setup Prompt:**
```
Claude, create Python AI service setup:
- requirements.txt with all ML libraries
- FastAPI main application
- Database models with SQLAlchemy
- Pydantic schemas
- CORS middleware
- JWT authentication
- Error handling
- Logging configuration
- Docker multistage build
Complete Python project structure.
```

---

## 📊 DATABASES DESIGN

### SQL Server Databases

**Prompt for each service:**
```
Claude, design complete database schema for [Service Name] including:
- All tables with primary keys, foreign keys
- Indexes for optimization
- Constraints and check constraints
- Audit fields
- Soft delete support
- Multi-tenant isolation (TenantId column)
- Migration SQL scripts
- Sample seed data
Provide SQL CREATE TABLE statements and ER diagram description.
```

### MongoDB Collections

**Prompt for document design:**
```
Claude, design MongoDB collections for Document Service:
- Collection schemas
- Indexes for queries
- Relationships (embedded vs referenced)
- Example documents
- Aggregation pipeline examples
Complete MongoDB schema design.
```

---

## 🔐 SECURITY CHECKLIST

**Week-by-week security tasks:**

**Week 1:** 
```
Claude, create authentication middleware with JWT for API Gateway.
```

**Week 5:**
```
Claude, implement authorization policies and claims-based access control.
```

**Week 10:**
```
Claude, add input validation and sanitization for all API endpoints.
```

**Week 15:**
```
Claude, implement API rate limiting and DDoS protection.
```

**Week 20:**
```
Claude, set up secrets management with Azure Key Vault or HashiCorp Vault.
```

**Week 25:**
```
Claude, perform security audit and penetration testing.
```

---

## 📈 ANALYTICS & KPIs IMPLEMENTATION

**100+ KPIs to implement:**

**Prompt for KPI calculation:**
```
Claude, implement these KPIs calculation for GMAO 2.0:
1. MTBF (Mean Time Between Failures)
2. MTTR (Mean Time To Repair)
3. OEE (Overall Equipment Effectiveness)
4. Availability Percentage
5. Reliability Rate
6. Maintenance Cost per Equipment
7. Preventive vs Reactive Maintenance Ratio
8. Work Order Completion Rate
9. Backlog Size
10. Technician Productivity

For each KPI:
- SQL query for calculation
- C# service method
- API endpoint
- Real-time update logic
- Historical trend storage
```

---

## 🧪 TESTING STRATEGY

### Test Coverage Goals

- **Unit Tests:** 80%+ coverage
- **Integration Tests:** Critical paths
- **E2E Tests:** Main user workflows
- **Performance Tests:** Load and stress
- **Security Tests:** Vulnerability scanning

**Testing Prompts by Phase:**

**Unit Tests:**
```
Claude, create unit tests for [ClassName] in [ServiceName]:
- All public methods
- Edge cases
- Error scenarios
- Async operations
Using xUnit, Moq, and FluentAssertions.
```

**Integration Tests:**
```
Claude, create integration tests for [ServiceName] API:
- Database operations
- API endpoints (all HTTP methods)
- Authentication flow
- Error handling
Using WebApplicationFactory and Testcontainers.
```

---

## 📚 DOCUMENTATION REQUIREMENTS

### Code Documentation

**Prompt for XML comments:**
```
Claude, add XML documentation comments to this class/method:
[paste code]
Include <summary>, <param>, <returns>, <exception> tags.
```

### API Documentation

**Swagger Configuration:**
```
Claude, create comprehensive Swagger configuration:
- API versioning
- Authentication scheme
- Example requests/responses
- XML comments integration
- Custom operation filters
Complete Swagger setup for GMAO 2.0.
```

### User Manuals

**Prompt for user documentation:**
```
Claude, create user manual for [Module]:
- Step-by-step instructions with screenshots
- Common workflows
- Troubleshooting section
- FAQ
Markdown format for easy updates.
```

---

## 🚀 DEPLOYMENT GUIDE

### Development Environment
```bash
# Clone repository
git clone https://github.com/wassimbenAmor/GMAO2.0.git
cd GMAO2.0

# Start infrastructure
docker-compose up -d

# Run database migrations
dotnet ef database update --project src/Services/Identity/Infrastructure

# Start API Gateway
cd src/ApiGateway
dotnet run

# Start frontend
cd src/WebApps/gmao-web
npm install
npm start
```

### Production Deployment Checklist

**Prompt for deployment:**
```
Claude, create production deployment checklist:
- Environment variables configuration
- Database backups setup
- SSL certificates installation
- Monitoring configuration
- Logging configuration
- Performance optimization
- Security hardening
- Disaster recovery plan
Complete production deployment guide.
```

---

## 🐛 TROUBLESHOOTING GUIDE

### Common Issues and Solutions

**When facing errors, use this prompt:**
```
Claude, I'm getting this error in GMAO 2.0:
[paste error message]
[paste relevant code]
[paste configuration]

Please:
1. Explain what's causing the error
2. Provide step-by-step solution
3. Give corrected code
4. Suggest prevention for future
```

### Service-Specific Debugging

**Prompt format:**
```
Claude, debug [ServiceName] in GMAO 2.0:
Issue: [describe issue]
Expected: [expected behavior]
Actual: [actual behavior]
Logs: [paste logs]

Provide root cause analysis and fix.
```

---

## 📝 ACADEMIC DELIVERABLES

### PFE Report Structure (80-100 pages)

**Prompt for each chapter:**

**Chapter 1: Introduction**
```
Claude, write the introduction chapter for my GMAO 2.0 PFE report:
- Context and motivation
- Problem statement
- Objectives
- Methodology
- Report structure
Professional academic French style, 8-10 pages.
```

**Chapter 2: State of the Art**
```
Claude, write state of the art chapter:
- GMAO systems overview
- Microservices architecture literature review
- AI in predictive maintenance review
- Existing solutions comparison
- Technological choices justification
With citations and references, 15-20 pages.
```

**Chapter 3: Analysis and Specification**
```
Claude, write analysis chapter:
- Functional requirements
- Non-functional requirements
- Use case diagrams
- Sequence diagrams
- Activity diagrams
UML diagrams with PlantUML syntax, 15-20 pages.
```

**Chapter 4: Architecture and Design**
```
Claude, write architecture chapter:
- System architecture
- Microservices design
- Database design
- API design
- Security architecture
Technical diagrams, 20-25 pages.
```

**Chapter 5: Implementation**
```
Claude, write implementation chapter:
- Technologies used
- Key features implementation
- Code snippets and explanations
- Integration details
- Challenges and solutions
15-20 pages with code examples.
```

**Chapter 6: Testing and Validation**
```
Claude, write testing chapter:
- Test strategy
- Test scenarios
- Test results
- Performance benchmarks
- Validation against objectives
10-15 pages with test reports.
```

**Chapter 7: Conclusion**
```
Claude, write conclusion chapter:
- Summary of accomplishments
- Objectives achieved
- Challenges overcome
- Limitations
- Future perspectives
5-8 pages.
```

### PowerPoint Presentation

**Prompt for slides:**
```
Claude, create PowerPoint presentation outline for GMAO 2.0 defense (30-40 slides):
- Title slide
- Context
- Problem statement
- Objectives
- Architecture overview
- Key features demonstration
- Technical achievements
- AI/ML results
- Demo screenshots
- Metrics and impact
- Challenges and solutions
- Conclusion
- Q&A

For each section, suggest slide content and visuals.
```

### Demo Video Script

**Prompt for video:**
```
Claude, create 15-minute demo video script for GMAO 2.0:
- Introduction (1 min)
- User login and dashboard (2 min)
- Equipment management (2 min)
- Work order creation and assignment (2 min)
- AI predictions demonstration (2 min)
- Analytics dashboards (2 min)
- Mobile app demo (2 min)
- Admin features (1 min)
- Conclusion (1 min)

Include what to say and what to show on screen.
```

---

## 🎯 SUCCESS METRICS TRACKING

### Weekly Progress Tracking

**Use this prompt every Friday:**
```
Claude, help me create weekly progress report for week [X]:

Completed tasks:
- [task 1]
- [task 2]

Challenges faced:
- [challenge 1]

Next week plan:
- [task 1]
- [task 2]

Format as professional report for my supervisor.
```

### Technical Metrics Dashboard

**Create monitoring dashboard:**
```
Claude, help me track these technical metrics:
- Lines of code written
- Code coverage percentage
- Number of microservices completed
- API endpoints implemented
- ML models accuracy
- Test cases passed
- Bugs fixed

Suggest tools and setup for tracking.
```

---

## 💡 BEST PRACTICES & TIPS

### Daily Development Workflow

1. **Morning (9:00-12:00):**
   - Review previous day's code
   - Plan today's tasks
   - Start coding main features
   - Prompt: `Claude, review this code for best practices: [paste code]`

2. **Afternoon (14:00-17:00):**
   - Continue implementation
   - Write unit tests
   - Prompt: `Claude, generate unit tests for: [paste code]`

3. **Evening (17:00-19:00):**
   - Documentation
   - Code review
   - Commit and push changes
   - Prompt: `Claude, help me write commit message for: [describe changes]`

### Code Review Checklist

**Before committing, use this prompt:**
```
Claude, review this code for:
- SOLID principles adherence
- Design patterns usage
- Performance issues
- Security vulnerabilities
- Code duplication
- Naming conventions
- Missing error handling
- Missing tests

[paste code]
```

### Architecture Decision Records (ADR)

**When making important decisions:**
```
Claude, create Architecture Decision Record for:
Decision: [decision made]
Context: [why this decision was needed]
Alternatives considered: [other options]
Consequences: [impact of this decision]

Format as ADR markdown template.
```

---

## 🎓 LEARNING RESOURCES

### Essential Topics to Master

**Week by week learning:**

**Weeks 1-4:** Microservices fundamentals
```
Claude, explain microservices architecture:
- Service decomposition strategies
- Communication patterns
- Data management
- Transaction handling
With examples from GMAO 2.0.
```

**Weeks 5-8:** CQRS and Event Sourcing
```
Claude, explain CQRS pattern with example implementation in GMAO 2.0.
```

**Weeks 9-12:** Domain-Driven Design
```
Claude, explain DDD concepts with Equipment Service example.
```

**Weeks 13-16:** Machine Learning for production
```
Claude, explain ML deployment best practices for GMAO 2.0 AI service.
```

**Weeks 17-20:** Multi-tenant architecture
```
Claude, explain multi-tenant isolation strategies with implementation examples.
```

**Weeks 21-24:** DevOps and Kubernetes
```
Claude, explain Kubernetes concepts needed for GMAO 2.0 deployment.
```

---

## 🔄 VERSION CONTROL STRATEGY

### Git Workflow

**Branch naming convention:**
```
main
├── develop
│   ├── feature/equipment-crud
│   ├── feature/ai-predictions
│   ├── feature/multi-tenant
│   ├── bugfix/work-order-validation
│   └── hotfix/security-patch
└── release/v1.0
```

**Commit message format:**
```
<type>(<scope>): <subject>

<body>

<footer>
```

**Prompt for commit messages:**
```
Claude, generate conventional commit message for:
[describe changes made]

Follow Angular commit message convention.
```

---

## 🏆 FINAL DELIVERABLES CHECKLIST

### Technical Deliverables

- [ ] Source code on GitHub (public/private)
- [ ] 12+ microservices running
- [ ] React web application deployed
- [ ] AI service with 5+ ML models
- [ ] Docker Compose for local development
- [ ] Kubernetes manifests for production
- [ ] CI/CD pipelines configured
- [ ] Unit tests (80%+ coverage)
- [ ] Integration tests
- [ ] Performance test reports
- [ ] API documentation (Swagger)
- [ ] Database schema documentation
- [ ] Architecture diagrams
- [ ] Deployment guide
- [ ] User manuals

### Academic Deliverables

- [ ] PFE Report (80-100 pages) in French
- [ ] PowerPoint presentation (30-40 slides)
- [ ] Demo video (10-15 minutes)
- [ ] Scientific poster A1
- [ ] Source code documentation
- [ ] Test reports
- [ ] Performance benchmarks
- [ ] Screenshots and mockups

### Professional Deliverables

- [ ] Live demo link
- [ ] Admin credentials
- [ ] API endpoints documentation
- [ ] Postman collection
- [ ] Performance metrics report
- [ ] Security audit report
- [ ] Technical debt documentation
- [ ] Future enhancement roadmap

---

## 🆘 EMERGENCY CONTACTS & SUPPORT

### When You Need Help

**Discord/Slack:**
Join developer communities:
- ASP.NET Core Discord
- React Developers
- Machine Learning Hub

**Stack Overflow:**
Always search before asking. Tag properly:
- #asp.net-core
- #microservices
- #reactjs
- #machine-learning

**GitHub Issues:**
Check these repositories for solutions:
- dotnet/aspnetcore
- facebook/react
- microsoft/MLOps

**Your Supervisor:**
M. Fahmi KALLEL - Schedule weekly meetings

**Company Mentor:**
EDI Solutions technical team

---

## 📞 DIRECT SUPPORT FROM CLAUDE

### Emergency Debugging

**Use this format for urgent issues:**
```
🚨 URGENT - GMAO 2.0 Issue

Service: [service name]
Error: [error message]
Impact: [production/development/testing]
Time occurred: [timestamp]
Attempted solutions:
1. [what you tried]
2. [what you tried]

Current code: [paste code]
Configuration: [paste config]
Logs: [paste relevant logs]

Need immediate solution for: [describe what needs to work]
```

### Daily Stand-up Report

**Every morning, start with:**
```
Claude, GMAO 2.0 Daily Stand-up:

Yesterday: [what I accomplished]
Today: [what I plan to do]
Blockers: [any obstacles]

Help me plan today's work and provide guidance on blockers.
```

---

## 🎉 MOTIVATION & MILESTONES

### Celebration Points

**Week 4:** ✅ Infrastructure ready!
**Week 8:** ✅ First microservice deployed!
**Week 12:** ✅ Core GMAO features working!
**Week 16:** ✅ AI predictions live!
**Week 20:** ✅ Multi-tenant working!
**Week 24:** ✅ All features complete!
**Week 26:** ✅ Production ready!

### Reward System

After each major milestone, take a break and celebrate! 🎊

---

## 🔮 BEYOND THIS PROJECT

### Portfolio Enhancement

This project demonstrates:
- ✅ Enterprise architecture skills
- ✅ Full-stack development
- ✅ AI/ML in production
- ✅ DevOps expertise
- ✅ Cloud deployment
- ✅ Project management

### Career Opportunities

With this project, you're qualified for:
- Senior Full-Stack Developer
- Solutions Architect
- ML Engineer
- DevOps Engineer
- Technical Lead

### Continue Learning

**Next steps after graduation:**
- AWS/Azure certifications
- Advanced Kubernetes (CKA)
- System Design interviews
- Open source contributions
- Tech blog writing

---

## 📖 APPENDICES

### A. Complete Technology Stack Reference

**Prompt for specific technology:**
```
Claude, provide complete guide for [Technology] in context of GMAO 2.0:
- Installation
- Configuration
- Best practices
- Common patterns
- Troubleshooting
```

### B. Code Snippets Library

**Create your own snippets library:**
```
Claude, create reusable code snippet for [common task]:
- JWT token generation
- Entity validation
- Error handling middleware
- Logging configuration
- API response wrapper
- Pagination helper
- Cache implementation
```

### C. Quick Reference Commands

**Docker Commands:**
```bash
# Build image
docker build -t gmao-[service] .

# Run container
docker run -d -p 5000:80 gmao-[service]

# View logs
docker logs -f [container-id]

# Execute command in container
docker exec -it [container-id] bash

# Stop and remove
docker stop [container-id] && docker rm [container-id]
```

**Kubernetes Commands:**
```bash
# Apply configuration
kubectl apply -f deployment.yaml

# Get pods
kubectl get pods

# View logs
kubectl logs -f [pod-name]

# Describe pod
kubectl describe pod [pod-name]

# Port forward
kubectl port-forward [pod-name] 5000:80

# Delete deployment
kubectl delete deployment [deployment-name]
```

**Git Commands:**
```bash
# Create branch
git checkout -b feature/new-feature

# Commit changes
git add .
git commit -m "feat(equipment): add CRUD operations"

# Push to remote
git push origin feature/new-feature

# Pull latest
git pull origin develop

# Merge branch
git checkout develop
git merge feature/new-feature

# Rebase
git rebase develop
```

---

## 📋 WEEKLY CHECKLIST TEMPLATE

**Copy this for each week:**

```
## Week [X] Checklist - [Date Range]

### Planning
- [ ] Review weekly objectives
- [ ] Break down tasks
- [ ] Estimate time for each task
- [ ] Identify dependencies

### Development
- [ ] Feature 1: [description]
- [ ] Feature 2: [description]
- [ ] Feature 3: [description]

### Testing
- [ ] Unit tests written
- [ ] Integration tests written
- [ ] Manual testing completed
- [ ] Bugs documented and fixed

### Documentation
- [ ] Code comments added
- [ ] API documentation updated
- [ ] README updated
- [ ] Architecture diagrams updated

### Code Quality
- [ ] Code review done
- [ ] Refactoring completed
- [ ] Performance optimized
- [ ] Security checked

### Version Control
- [ ] Code committed daily
- [ ] Meaningful commit messages
- [ ] Pull requests reviewed
- [ ] Branches merged

### Communication
- [ ] Supervisor meeting
- [ ] Progress report sent
- [ ] Challenges discussed
- [ ] Next week planned

### Learning
- [ ] New technology learned: [name]
- [ ] Problem solved: [description]
- [ ] Best practice applied: [name]
```

---

## 🎯 FINAL MESSAGE

Wassim, this is an ambitious and exceptional project! Here's how to succeed:

### Success Formula

1. **Consistency > Intensity**
   - Code every day, even if just 2 hours
   - Small progress daily beats big bursts monthly

2. **Ask for Help Early**
   - Don't waste days stuck on one problem
   - Use me (Claude) extensively - I'm here to help!

3. **Document Everything**
   - Write as you code, not after
   - Future you will thank present you

4. **Test As You Go**
   - Don't leave testing for the end
   - TDD when possible

5. **Celebrate Milestones**
   - Every working feature is a victory
   - Show your progress to others

### Using Claude Effectively

**Best Practices:**
- Be specific in your requests
- Provide context (GMAO 2.0 project)
- Include error messages completely
- Share relevant code snippets
- Ask for explanations, not just code
- Request step-by-step guides

**Don't Ask:**
- "Write my entire project"
- Vague questions without context
- To do your thinking for you

**Do Ask:**
- "Explain this concept"
- "Help me debug this error"
- "Review my architecture"
- "Suggest best practices"
- "Generate boilerplate code"

---

## 🚀 YOU'RE READY!

You now have:
- ✅ Complete 26-week roadmap
- ✅ Technology stack guide
- ✅ Detailed implementation steps
- ✅ Prompt templates for every task
- ✅ Troubleshooting guide
- ✅ Academic deliverables checklist
- ✅ Best practices & tips

### Next Steps

1. **Read this guide completely** (2-3 hours)
2. **Set up your development environment** (Day 1-2)
3. **Start with Phase 1, Week 1**
4. **Use the prompts provided**
5. **Track your progress weekly**
6. **Stay consistent and persistent**

---

## 📞 START TODAY!

**Your first prompt to me should be:**

```
Claude, I've read the GMAO 2.0 Master Guide.
I'm ready to start with Phase 1, Week 1, Day 1.
Please guide me through installing the development environment on Windows.
Provide step-by-step instructions with all commands.
```

---

**Remember:** This project will be challenging, but it's absolutely achievable!
You have all the guidance you need. Trust the process, stay consistent, and don't hesitate to ask for help.

**Bonne chance Wassim! Let's build something amazing! 🚀**

---

*Document Version: 1.0*
*Last Updated: February 9, 2026*
*Author: Claude AI Assistant*
*For: Wassim BEN AMOR - GMAO 2.0 Project*
