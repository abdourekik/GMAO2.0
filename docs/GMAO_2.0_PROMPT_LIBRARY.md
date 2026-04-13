# GMAO 2.0 - PROMPT LIBRARY
## Copy-Paste Ready Prompts for Claude

This document contains ready-to-use prompts organized by task type. Simply copy and modify them as needed.

---

## 🏗 ARCHITECTURE & DESIGN

### Microservice Structure
```
Claude, create complete Clean Architecture structure for [SERVICE_NAME] microservice in GMAO 2.0:
- Domain layer (Entities, Value Objects, Events, Interfaces)
- Application layer (Commands, Queries, DTOs, Validators, Behaviors)
- Infrastructure layer (DbContext, Repositories, External Services)
- API layer (Controllers, Filters, Middleware)
- Include all necessary files, interfaces, and base classes
- Follow CQRS pattern with MediatR
- Add comprehensive error handling
```

### Database Schema
```
Claude, design complete database schema for [SERVICE_NAME] with:
- All tables with fields, data types, constraints
- Primary keys and foreign keys
- Indexes for optimization
- Multi-tenant support (TenantId column)
- Audit fields (CreatedAt, CreatedBy, UpdatedAt, UpdatedBy)
- Soft delete support (IsDeleted, DeletedAt)
- Sample seed data
Provide SQL CREATE TABLE statements and explain relationships.
```

### API Design
```
Claude, design RESTful API for [FEATURE] in GMAO 2.0:
- All endpoints (GET, POST, PUT, DELETE)
- Request/Response DTOs
- Status codes and error responses
- Query parameters and pagination
- Filtering, sorting, searching
- Authentication and authorization requirements
- Swagger documentation examples
Follow REST best practices.
```

---

## 💻 IMPLEMENTATION

### CRUD Operations
```
Claude, implement complete CRUD operations for [ENTITY] in GMAO 2.0:
- Create Command with validation (FluentValidation)
- Update Command with validation
- Delete Command (soft delete)
- GetById Query
- GetAll Query with pagination, filtering, sorting
- Include all handlers, validators, DTOs
- Add proper error handling
- Include unit tests
Use Clean Architecture and CQRS pattern.
```

### Entity with Relationships
```
Claude, create [ENTITY] entity for GMAO 2.0 with:
- All properties with correct data types
- Navigation properties for relationships
- Domain events
- Business logic methods
- Validation rules
- Audit properties
- Relationships to: [list related entities]
Follow Domain-Driven Design principles.
```

### API Controller
```
Claude, create [CONTROLLER_NAME] API controller for GMAO 2.0:
- All CRUD endpoints
- Async operations
- Proper HTTP status codes
- Input validation
- Error handling
- Swagger documentation comments
- Authorization attributes
Follow ASP.NET Core best practices.
```

### Service Layer
```
Claude, implement [SERVICE_NAME] service with:
- Interface definition
- Implementation class
- All business logic methods
- Dependency injection setup
- Error handling and logging
- Transaction management
- Integration with repositories
Follow SOLID principles.
```

---

## 🧪 TESTING

### Unit Tests
```
Claude, create comprehensive unit tests for [CLASS_NAME]:
- Test all public methods
- Test edge cases and boundary conditions
- Test error scenarios
- Test async operations
- Mock all dependencies using Moq
- Use FluentAssertions for readable assertions
- Arrange-Act-Assert pattern
- Aim for 90%+ code coverage
Use xUnit framework.
```

### Integration Tests
```
Claude, create integration tests for [SERVICE_NAME] API:
- Setup test database with Testcontainers
- Test all API endpoints
- Test authentication flow
- Test data persistence
- Test error responses
- Setup and teardown fixtures
Use WebApplicationFactory.
```

### Test Data Builders
```
Claude, create test data builder for [ENTITY]:
- Builder class with fluent API
- Default valid object creation
- Methods to customize properties
- Support for related entities
- Example usage in tests
Follow Test Data Builder pattern.
```

---

## 🤖 AI/ML IMPLEMENTATION

### Predictive Model
```
Claude, create predictive maintenance model for GMAO 2.0:
- Data preprocessing pipeline (cleaning, normalization)
- Feature engineering (rolling windows, lag features, aggregations)
- LSTM model architecture with TensorFlow/Keras
- Training script with hyperparameter tuning
- Model evaluation metrics (RMSE, MAE, R², Accuracy)
- Model serialization and loading
- Prediction API endpoint
- Confidence intervals for predictions
Include complete Python code with detailed comments.
```

### Anomaly Detection
```
Claude, implement anomaly detection system:
- Real-time sensor data processing
- Feature scaling and normalization
- Isolation Forest model implementation (or Autoencoder)
- Threshold tuning for anomaly scoring
- Alert generation logic
- API endpoint for anomaly detection
- Visualization data preparation
Use Scikit-learn or TensorFlow.
```

### Time Series Forecasting
```
Claude, create time series forecasting model using Prophet:
- Data preparation for Prophet
- Model configuration with seasonality
- Holiday effects handling
- Trend changepoints
- Forecast generation
- Confidence intervals
- Forecast visualization data
- API endpoint for forecasting
Complete implementation with Meta Prophet library.
```

### Model Training Pipeline
```
Claude, create ML model training pipeline:
- Data extraction from database
- Train/validation/test split
- Feature preprocessing
- Model training with cross-validation
- Hyperparameter optimization (GridSearch or Bayesian)
- Model evaluation and comparison
- Model versioning and storage
- Training metrics logging
- Automated retraining schedule
Complete MLOps pipeline.
```

---

## 🎨 FRONTEND DEVELOPMENT

### React Component
```
Claude, create [COMPONENT_NAME] React component for GMAO 2.0:
- TypeScript interface for props
- State management with hooks
- Form handling with Formik or React Hook Form
- Validation with Yup
- API integration with React Query
- Loading and error states
- Responsive design with Material-UI/Ant Design
- Accessibility (ARIA labels)
- Component tests with React Testing Library
```

### Redux Slice
```
Claude, create Redux Toolkit slice for [FEATURE]:
- Initial state interface
- Async thunks for API calls
- Reducers for state updates
- Selectors for accessing state
- Error handling
- Loading states
- Optimistic updates
- Integration with React Query for caching
```

### API Service
```
Claude, create API service for [RESOURCE] in React:
- Axios instance with interceptors
- CRUD methods (getAll, getById, create, update, delete)
- Request/response TypeScript interfaces
- Error handling and transformation
- Request cancellation
- Retry logic
- Authentication headers
- React Query hooks for each method
```

### Form Component
```
Claude, create form component for [ENTITY] with:
- Formik setup
- Yup validation schema
- All form fields
- Submit handler
- Error display
- Success notification
- Reset functionality
- Material-UI form components
- TypeScript types
- Accessibility features
```

---

## 🐳 DEVOPS & DEPLOYMENT

### Docker Configuration
```
Claude, create Dockerfile for [SERVICE_NAME]:
- Multi-stage build
- Base image selection
- Dependency caching
- Security best practices (non-root user)
- Health check
- Environment variables
- Optimal layer caching
- Production-ready configuration
```

### Docker Compose
```
Claude, create docker-compose.yml for GMAO 2.0 development:
- All microservices
- Databases (SQL Server, MongoDB, PostgreSQL, Redis)
- Message broker (RabbitMQ)
- ElasticSearch and Kibana
- Prometheus and Grafana
- Networks configuration
- Volumes for data persistence
- Environment variables
- Health checks
- Dependency ordering
```

### Kubernetes Deployment
```
Claude, create Kubernetes manifests for [SERVICE_NAME]:
- Deployment with replicas
- Service (ClusterIP/LoadBalancer)
- ConfigMap for configuration
- Secret for sensitive data
- Horizontal Pod Autoscaler (HPA)
- Resource limits and requests
- Liveness and readiness probes
- Rolling update strategy
- Persistent Volume Claim (if needed)
Complete K8s configuration.
```

### CI/CD Pipeline
```
Claude, create GitHub Actions workflow for [SERVICE_NAME]:
- Trigger on push/pull request
- Checkout code
- Setup build environment
- Restore dependencies
- Build project
- Run tests with coverage
- SonarCloud analysis
- Build Docker image
- Push to registry
- Deploy to Kubernetes
- Notifications on failure
Complete .github/workflows/[service].yml file.
```

### Helm Chart
```
Claude, create Helm chart for [SERVICE_NAME]:
- Chart.yaml
- values.yaml with all configurations
- Deployment template
- Service template
- ConfigMap template
- Secret template
- Ingress template
- HPA template
- Notes.txt with usage instructions
Complete Helm chart structure.
```

---

## 🔐 SECURITY

### Authentication Middleware
```
Claude, create JWT authentication middleware for API Gateway:
- Token validation logic
- Claims extraction
- Authorization header parsing
- Token expiration checking
- Refresh token mechanism
- User context population
- Error responses
- Integration with Identity Service
Complete middleware implementation.
```

### Authorization Policy
```
Claude, implement role-based authorization:
- Authorization policies definition
- Claims requirements
- Role validation
- Resource-based authorization
- Policy handlers
- Custom authorization requirements
- Integration with API endpoints
- Multi-tenant isolation enforcement
```

### Input Validation
```
Claude, create input validation for [ENDPOINT]:
- FluentValidation validators
- All validation rules (required, length, format, range)
- Custom validation rules
- Cross-field validation
- Error message customization
- Integration with MediatR pipeline
- Unit tests for validators
```

### Security Headers
```
Claude, configure security headers for API:
- CORS policy
- Content Security Policy (CSP)
- X-Frame-Options
- X-Content-Type-Options
- Strict-Transport-Security
- Referrer-Policy
- Permissions-Policy
- Rate limiting middleware
Complete security hardening.
```

---

## 📊 ANALYTICS & REPORTING

### KPI Calculation
```
Claude, implement calculation for [KPI_NAME]:
- SQL query for data aggregation
- C# service method
- Caching strategy
- Real-time update trigger
- Historical data storage
- API endpoint
- Data transfer object
- Unit tests for calculation logic
For GMAO 2.0 Analytics Service.
```

### Dashboard Data Endpoint
```
Claude, create dashboard data API endpoint:
- Query all required KPIs
- Date range filtering
- Comparison with previous period
- Trend calculation
- Data formatting for charts
- Caching with Redis
- Performance optimization
- Response DTO structure
For Analytics Dashboard.
```

### Report Generation
```
Claude, implement PDF report generation:
- Report template design
- Data collection logic
- PDF generation library setup (QuestPDF or iTextSharp)
- Charts and graphs inclusion
- Styling and branding
- Export endpoint
- Async processing
- Email delivery option
For GMAO 2.0 reporting.
```

### Excel Export
```
Claude, create Excel export functionality:
- EPPlus or ClosedXML setup
- Data formatting
- Multiple sheets support
- Charts and formatting
- Column styling
- Filters and freeze panes
- Export API endpoint
- Large dataset handling (streaming)
```

---

## 🔄 INTEGRATION

### Message Bus Integration
```
Claude, implement RabbitMQ integration:
- Connection factory setup
- Publisher service
- Consumer service
- Message serialization
- Error handling and retry
- Dead letter queue
- Integration events definition
- Pub/Sub pattern implementation
For [SERVICE_NAME] microservice.
```

### External API Integration
```
Claude, create integration with [EXTERNAL_API]:
- HTTP client configuration
- Authentication handling
- API client wrapper
- Request/response models
- Error handling
- Retry policy with Polly
- Rate limiting handling
- Caching strategy
- Integration tests
```

### ERP Connector
```
Claude, implement [ERP_SYSTEM] connector:
- Connection setup
- Authentication
- Data mapping
- CRUD operations
- Sync status tracking
- Error handling and logging
- Webhook support
- Scheduled sync job
For GMAO 2.0 Integration Service.
```

### Webhook Implementation
```
Claude, create webhook system:
- Webhook registration endpoint
- Event subscription management
- Webhook delivery service
- Retry mechanism
- Signature verification
- Webhook logs
- Testing endpoint
- Webhook management UI
```

---

## 📝 DOCUMENTATION

### API Documentation
```
Claude, generate API documentation for [SERVICE_NAME]:
- All endpoints description
- Request/response examples
- Status codes explanation
- Authentication requirements
- Error responses
- Rate limits
- Example curl commands
- Postman collection
Use OpenAPI/Swagger specification.
```

### Code Documentation
```
Claude, add XML documentation comments to:
[paste code without comments]

Include:
- <summary> for class/method description
- <param> for all parameters
- <returns> for return value description
- <exception> for thrown exceptions
- <example> with usage examples
- <remarks> for additional notes
```

### User Manual
```
Claude, create user manual for [FEATURE]:
- Feature overview
- Step-by-step instructions
- Screenshots placeholders
- Common workflows
- Tips and best practices
- Troubleshooting section
- FAQ
Markdown format with clear structure.
```

### Technical Architecture Document
```
Claude, write technical architecture document for GMAO 2.0:
- System overview
- Architecture diagrams (C4 model)
- Technology stack justification
- Microservices list and responsibilities
- Data flow diagrams
- Security architecture
- Deployment architecture
- Scalability considerations
- Technology decisions (ADR format)
Professional documentation style.
```

---

## 🐛 DEBUGGING

### Debug Complex Issue
```
Claude, help me debug this issue in GMAO 2.0:

**Service:** [service name]
**Feature:** [feature name]
**Expected behavior:** [what should happen]
**Actual behavior:** [what actually happens]
**Steps to reproduce:**
1. [step 1]
2. [step 2]
3. [step 3]

**Error message:**
```
[paste error]
```

**Relevant code:**
```
[paste code]
```

**Configuration:**
```
[paste config]
```

**Logs:**
```
[paste logs]
```

Please:
1. Identify root cause
2. Provide step-by-step solution
3. Give corrected code
4. Explain why it happened
5. Suggest prevention for future
```

### Performance Issue
```
Claude, help optimize performance for [FEATURE]:

**Current performance:** [describe metrics]
**Expected performance:** [target metrics]
**Bottleneck location:** [where slowdown occurs]

**Code:**
```
[paste slow code]
```

**Database queries:**
```
[paste queries with execution time]
```

**Profiling results:**
```
[paste profiling data]
```

Please suggest:
1. Database optimization (indexes, query rewrite)
2. Code optimization
3. Caching strategy
4. Architecture improvements
5. Monitoring setup
```

### Database Performance
```
Claude, optimize this database query:

**Current query:**
```sql
[paste query]
```

**Execution time:** [time]
**Rows returned:** [count]
**Table sizes:** [info]

**Indexes:**
```
[paste index list]
```

Please provide:
1. Optimized query
2. Recommended indexes
3. Query execution plan analysis
4. Performance comparison
```

---

## 📚 LEARNING

### Concept Explanation
```
Claude, explain [CONCEPT] in context of GMAO 2.0:
- What it is
- Why we use it
- How it works
- Where we use it in the project
- Example implementation
- Best practices
- Common pitfalls
- Resources for deep dive
```

### Design Pattern
```
Claude, explain [PATTERN_NAME] pattern:
- Pattern definition and intent
- Problem it solves
- UML diagram description
- Implementation in C#/TypeScript
- Real example from GMAO 2.0
- When to use vs when not to use
- Related patterns
```

### Code Review
```
Claude, review this code for best practices:

```[language]
[paste code]
```

Review for:
- SOLID principles adherence
- Design patterns usage
- Performance issues
- Security vulnerabilities
- Code duplication
- Naming conventions
- Error handling
- Testability
- Documentation
- Edge cases handling

Provide specific suggestions with corrected code examples.
```

---

## 📈 PROJECT MANAGEMENT

### Weekly Report
```
Claude, help me create weekly progress report for Week [X]:

**Completed tasks:**
- [task 1 with details]
- [task 2 with details]
- [task 3 with details]

**Challenges faced:**
- [challenge 1 and how I tried to solve it]
- [challenge 2 and how I tried to solve it]

**Lessons learned:**
- [lesson 1]
- [lesson 2]

**Next week plan:**
- [task 1]
- [task 2]
- [task 3]

**Support needed:**
- [area where I need help]

Format as professional report for my supervisor M. Fahmi KALLEL.
Include metrics (lines of code, tests written, features completed).
```

### Feature Estimation
```
Claude, help me estimate [FEATURE]:

**Feature description:** [describe feature]

**Requirements:**
- [requirement 1]
- [requirement 2]

**Technical considerations:**
- [consideration 1]
- [consideration 2]

**Dependencies:** [list dependencies]

Provide:
1. Task breakdown (subtasks)
2. Time estimate per task
3. Total time estimate
4. Risk factors
5. Prerequisites
6. Testing effort
```

### Sprint Planning
```
Claude, help me plan this sprint:

**Sprint duration:** [X weeks]
**Available hours:** [Y hours]
**Current velocity:** [Z story points]

**Backlog items:**
1. [item 1 with priority]
2. [item 2 with priority]
3. [item 3 with priority]

**Technical debt:**
- [debt item 1]
- [debt item 2]

Suggest:
1. Items to include in sprint
2. Daily task breakdown
3. Risk mitigation
4. Testing strategy
```

---

## 🎓 ACADEMIC

### PFE Report Chapter
```
Claude, write [CHAPTER_NAME] chapter for my GMAO 2.0 PFE report:

**Chapter focus:** [main topic]
**Required sections:**
- [section 1]
- [section 2]
- [section 3]

**Key points to cover:**
- [point 1]
- [point 2]

**Page count:** [X-Y pages]
**Style:** Academic French, professional tone

Include:
- Introduction and objectives
- Technical details with diagrams
- Code examples (if applicable)
- Results and analysis
- Conclusion
- References
```

### Diagram Generation
```
Claude, create PlantUML diagram for [DIAGRAM_TYPE]:

**Purpose:** [what the diagram should show]
**Elements:**
- [element 1]
- [element 2]
- [element 3]

**Relationships:**
- [relationship description]

Generate PlantUML code for:
- Class diagram / Sequence diagram / Component diagram / Activity diagram
Include styling and clear labels.
```

### Literature Review
```
Claude, help with literature review for [TOPIC]:

**Research question:** [question]
**Key areas:**
- [area 1]
- [area 2]
- [area 3]

Provide:
1. Summary of key concepts
2. Existing solutions comparison
3. Technology trends
4. Research gaps
5. Relevance to GMAO 2.0
6. Citation suggestions (format: Author, Year)

Academic style for PFE report.
```

### Presentation Slide Content
```
Claude, create content for presentation slide:

**Slide topic:** [topic]
**Audience:** [professors, students, professionals]
**Duration:** [X minutes]

Include:
- Slide title
- Key bullet points (3-5 max)
- Talking points (what to say)
- Visual suggestion (diagram, chart, screenshot)
- Transition to next slide
```

---

## 🎯 QUICK FIXES

### Compilation Error
```
Claude, fix this compilation error:

**Error message:**
```
[paste error]
```

**Code:**
```[language]
[paste code around error]
```

**Project:** GMAO 2.0 [SERVICE_NAME]

Provide:
1. Explanation of error
2. Corrected code
3. Explanation of fix
```

### Null Reference Error
```
Claude, help fix NullReferenceException:

**Stack trace:**
```
[paste stack trace]
```

**Code:**
```csharp
[paste code]
```

Provide:
1. Root cause analysis
2. Corrected code with null checks
3. Suggestions to prevent in future
```

### Dependency Injection Issue
```
Claude, fix dependency injection issue:

**Error:** [paste error]
**Service:** [service class]
**Startup configuration:**
```csharp
[paste DI configuration]
```

Provide correct DI setup.
```

---

## 💡 BONUS PROMPTS

### Refactoring
```
Claude, refactor this code following SOLID principles:

```[language]
[paste code]
```

Improve:
- Single Responsibility
- Code readability
- Testability
- Performance
- Error handling

Provide refactored code with explanations.
```

### Naming Suggestions
```
Claude, suggest better names for:
- Class: [current name] - does: [description]
- Method: [current name] - does: [description]
- Variable: [current name] - contains: [description]

Follow C#/TypeScript naming conventions.
```

### Generate Sample Data
```
Claude, generate sample data for [ENTITY]:
- [X] realistic records
- All required fields
- Valid relationships
- Various scenarios (normal, edge cases)

Format: SQL INSERT statements / JSON / CSV
For GMAO 2.0 testing.
```

### Configuration File
```
Claude, create configuration for [TOOL/SERVICE]:
- Production-ready settings
- Development settings
- Environment variables
- Security best practices
- Comments explaining each setting

For GMAO 2.0 [SERVICE_NAME].
```

---

## 📞 EMERGENCY TEMPLATES

### Production Issue
```
🚨 URGENT - GMAO 2.0 Production Issue

**Service:** [service name]
**Environment:** Production
**Impact:** [number] users affected
**Error:** [error message]
**Time occurred:** [timestamp]

**Symptoms:**
- [symptom 1]
- [symptom 2]

**Attempts made:**
1. [attempt 1 - result]
2. [attempt 2 - result]

**Current state:** [describe current situation]

**Logs:**
```
[paste recent logs]
```

**Need immediate solution to:** [what needs to work]

Claude, please provide step-by-step emergency fix.
```

### Demo Preparation
```
Claude, help me prepare demo for [AUDIENCE]:

**Demo date:** [date]
**Duration:** [minutes]
**Audience:** [who]
**Features to show:**
- [feature 1]
- [feature 2]
- [feature 3]

Provide:
1. Demo script (what to say and do)
2. Data preparation steps
3. Common issues and fixes
4. Impressive highlights
5. Q&A preparation
```

---

## 🔖 HOW TO USE THIS LIBRARY

1. **Find relevant section** based on your task
2. **Copy the prompt template**
3. **Fill in the [PLACEHOLDERS]** with your specific details
4. **Paste to Claude** and get detailed help
5. **Iterate** based on results

## 💡 TIPS FOR BETTER PROMPTS

1. **Be specific** - Include all relevant context
2. **Include code** - Paste actual code when asking for help
3. **Mention GMAO 2.0** - Always give project context
4. **State your goal** - Explain what you're trying to achieve
5. **Include errors** - Paste complete error messages
6. **Be clear** - Use simple, direct language
7. **Ask for examples** - Request code examples
8. **Request explanations** - Ask Claude to explain the solution

## 🎯 REMEMBER

- These are templates - modify them for your needs
- Combine multiple prompts for complex tasks
- Save your own successful prompts
- Update this library as you learn what works

---

**This is your Swiss Army knife for the next 6 months!**
**Bookmark this file and use it daily! 🚀**

*Version: 1.0*
*Created: February 9, 2026*
*For: Abderrahmen REKIK - GMAO 2.0 Project*
