# GMAO 2.0 - Intelligent Maintenance Management Platform

<div align="center">

[![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%209.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![RabbitMQ](https://img.shields.io/badge/RabbitMQ-3.12-FF6600?logo=rabbitmq&logoColor=white)](https://www.rabbitmq.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![MongoDB](https://img.shields.io/badge/MongoDB-7.0-47A248?logo=mongodb&logoColor=white)](https://www.mongodb.com/)
[![Docker](https://img.shields.io/badge/Docker-24.0-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

### 🎓 End-of-Studies Project (PFE) - Institut International de Technologie Sfax

**A modern, cloud-native CMMS platform built with microservices architecture, event-driven communication, and multi-tenant SaaS capabilities**

[Getting Started](#-quick-start) •
[Architecture](#-architecture) •
[Services](#-microservices-documentation) •
[Technologies](#-technology-stack) •
[Team](#-team)

</div>

---

## 📋 Table of Contents

- [Project Overview](#-project-overview)
- [Problem & Solution](#-problem--solution)
- [Architecture](#-architecture)
- [Microservices Documentation](#-microservices-documentation)
- [Technology Stack](#-technology-stack)
- [Quick Start](#-quick-start)
- [Features Implemented](#-features-implemented)
- [Development Roadmap](#-development-roadmap)
- [Team](#-team)
- [Project Context](#-project-context)

---

## 🎯 Project Overview

**GMAO 2.0** (Gestion de Maintenance Assistée par Ordinateur) is a next-generation **Computer-Aided Maintenance Management System (CMMS)** designed to revolutionize industrial maintenance operations through modern software architecture and intelligent automation.

### 🌟 Vision

To create a **scalable**, **multi-tenant**, **event-driven** maintenance management platform that leverages **microservices architecture** and **artificial intelligence** to transform reactive maintenance into predictive, cost-effective operations.

### 🎯 Key Objectives

- ✅ **Microservices Architecture** - Independently deployable, scalable services
- ✅ **Event-Driven Communication** - Asynchronous messaging with RabbitMQ
- ✅ **Multi-Tenant SaaS** - Complete data isolation and subscription management
- ✅ **Clean Architecture** - Domain-driven design with CQRS pattern preparation
- ✅ **Enterprise-Grade Security** - JWT authentication with role-based access control
- 🚧 **AI-Powered Predictions** - Failure prediction and intelligent scheduling (planned)
- 🚧 **Real-Time Analytics** - 100+ KPIs and interactive dashboards (planned)
- 🚧 **Mobile-First** - Progressive web app and React Native mobile app (planned)

---

## 🔍 Problem & Solution

### The Challenge

Traditional maintenance management systems face critical limitations:

| Problem | Impact |
|---------|--------|
| 🔴 **Reactive Maintenance** | 80% of breakdowns are unexpected, causing costly downtime |
| 🔴 **Manual Processes** | Paper-based workflows lead to 30-40% higher operational costs |
| 🔴 **Data Silos** | Disconnected systems prevent holistic analysis |
| 🔴 **Poor Scalability** | Monolithic architectures can't handle growth |
| 🔴 **Limited Mobility** | Technicians lack real-time access to critical information |

### Our Solution

GMAO 2.0 addresses these challenges through:

```
┌────────────────────────────────────────────────────────────────┐
│  Microservices Architecture + Event-Driven Communication       │
│  ─────────────────────────────────────────────────────────────│
│  ✓ Independent scaling of critical components                  │
│  ✓ Fault isolation - one service failure doesn't crash system │
│  ✓ Technology flexibility - best tool for each job            │
│  ✓ Continuous deployment - update services independently       │
└────────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────────┐
│  Multi-Tenant SaaS Architecture                                 │
│  ─────────────────────────────────────────────────────────────│
│  ✓ Complete data isolation between organizations              │
│  ✓ Subscription-based pricing (Trial, Basic, Pro, Enterprise) │
│  ✓ Usage quotas and feature flags per tenant                  │
│  ✓ White-label customization capabilities                      │
└────────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────────┐
│  Event-Driven Real-Time Updates                                 │
│  ─────────────────────────────────────────────────────────────│
│  ✓ Instant notifications on critical events                    │
│  ✓ Audit trail for compliance                                  │
│  ✓ Loosely coupled services for maintainability               │
│  ✓ Async processing for better performance                     │
└────────────────────────────────────────────────────────────────┘
```

---

## 🏗️ Architecture

### System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────┐
│                          EXTERNAL CLIENTS                                │
│                   (Web Browser, Mobile App, APIs)                        │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
                                 │ HTTPS
                                 ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                        🌐 API GATEWAY (YARP)                             │
│                          Port 5000 / 5001                                │
│  ┌────────────────────────────────────────────────────────────────┐    │
│  │  • Request Routing        • Path Transformation                │    │
│  │  • Load Balancing         • Service Discovery                  │    │
│  │  • CORS Management        • Health Check Aggregation           │    │
│  └────────────────────────────────────────────────────────────────┘    │
└────────────────────────────────┬────────────────────────────────────────┘
                                 │
         ┌───────────────────────┼───────────────────────┐
         │                       │                       │
         ▼                       ▼                       ▼
┌─────────────────┐   ┌──────────────────┐   ┌──────────────────┐
│  🔐 IDENTITY    │   │  ⚙️ EQUIPMENT     │   │  📋 WORKORDER    │
│    SERVICE      │   │    SERVICE        │   │    SERVICE       │
│   Port 5164     │   │   Port 5279       │   │   Port 5280      │
├─────────────────┤   ├──────────────────┤   ├──────────────────┤
│ • User Auth     │   │ • Asset Mgmt     │   │ • Task Mgmt      │
│ • JWT Tokens    │   │ • Maintenance    │   │ • Assignments    │
│ • Role Mgmt     │   │   History        │   │ • Scheduling     │
│ • Tenant Mgmt   │   │ • QR Codes       │   │ • Tracking       │
└────────┬────────┘   └────────┬─────────┘   └────────┬─────────┘
         │                     │                       │
         │                     │                       │
         └─────────────────────┼───────────────────────┘
                               │
                               ▼
                    ┌──────────────────┐
                    │  🔔 NOTIFICATION │
                    │     SERVICE      │
                    │    Port 5281     │
                    ├──────────────────┤
                    │ • Alerts         │
                    │ • Email/SMS      │
                    │ • Event Logging  │
                    │ • Push Notifs    │
                    └────────┬─────────┘
                             │
         ┌───────────────────┼───────────────────┐
         │                   │                   │
         ▼                   ▼                   ▼
┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
│  📊 SQL SERVER  │  │  🍃 MONGODB     │  │  💬 RABBITMQ    │
│   Port 1433     │  │   Port 27017    │  │  Port 5672      │
├─────────────────┤  ├─────────────────┤  ├─────────────────┤
│ GMAO_Identity   │  │ Notifications   │  │ Message Broker  │
│ GMAO_Equipment  │  │ Documents       │  │ Event Streaming │
│ GMAO_WorkOrder  │  │ Logs            │  │ Pub/Sub Topics  │
└─────────────────┘  └─────────────────┘  └─────────────────┘
         │                   │                   │
         └───────────────────┴───────────────────┘
                             │
                             ▼
                    ┌─────────────────┐
                    │  💾 REDIS       │
                    │   Port 6379     │
                    │  (Cache Layer)  │
                    └─────────────────┘
```

### Architecture Principles

#### 1️⃣ Clean Architecture (Domain-Centric Design)

Each microservice follows the **Clean Architecture** pattern with clear layer separation:

```
┌─────────────────────────────────────────────────────────┐
│                      API Layer                           │
│  Controllers, Middleware, DTOs, Program.cs              │
│  Dependencies: ↓ Application, Infrastructure            │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│                 Application Layer                        │
│  Business Logic, CQRS Handlers, Validators              │
│  Dependencies: ↓ Domain                                 │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│            Infrastructure Layer                          │
│  DbContext, Repositories, Message Publishers            │
│  Dependencies: ↓ Application, Domain                    │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│                  Domain Layer                            │
│  Entities, Value Objects, Domain Events                 │
│  Dependencies: NONE (Pure Business Logic)               │
└─────────────────────────────────────────────────────────┘
```

**Key Benefits:**
- ✅ Business logic independent of frameworks
- ✅ Testable without external dependencies
- ✅ Flexible to change infrastructure components
- ✅ Clear separation of concerns

#### 2️⃣ Event-Driven Architecture

Services communicate asynchronously via **RabbitMQ** using topic-based routing:

```
Service A                    RabbitMQ                     Service B
─────────                    ────────                     ─────────
   │                            │                            │
   │  Publish Event             │                            │
   │ ─────────────────────────> │                            │
   │  equipment.created         │                            │
   │                            │   Subscribe to Pattern     │
   │                            │ <────────────────────────  │
   │                            │   equipment.#              │
   │                            │                            │
   │                            │   Deliver Message          │
   │                            │ ─────────────────────────> │
   │                            │                            │
   │                            │                      Process Event
   │                            │                    ─────────────────
   │                            │                     Save Notification
```

**Routing Key Patterns:**
- `equipment.created` - New equipment added
- `equipment.updated` - Equipment modified
- `workorder.created` - New work order
- `workorder.assigned` - Work order assigned to technician
- `workorder.completed` - Work order finished

#### 3️⃣ Database-Per-Service Pattern

Each microservice owns its database for complete autonomy:

| Service | Database | Technology | Purpose |
|---------|----------|------------|---------|
| **Identity** | GMAO_Identity | SQL Server | Users, roles, tenants, authentication |
| **Equipment** | GMAO_Equipment | SQL Server | Assets, maintenance history, locations |
| **WorkOrder** | GMAO_WorkOrder | SQL Server | Tasks, assignments, schedules |
| **Notification** | Notifications DB | MongoDB | Alerts, messages, event logs |

**Benefits:**
- 🔸 Independent scaling based on workload
- 🔸 Technology flexibility (SQL vs NoSQL)
- 🔸 Fault isolation - database issues don't cascade
- 🔸 Easier schema evolution and migrations

#### 4️⃣ Multi-Tenancy Architecture

**Tenant Isolation Strategy: Database-per-Tenant (Logical Separation)**

```
Request Flow:
─────────────
User Login → JWT Token Generated
            ↓
      Token includes TenantId claim
            ↓
    API Gateway validates token
            ↓
  Service extracts TenantId from JWT
            ↓
   Query filter: WHERE TenantId = @tenantId
            ↓
      Return only tenant's data
```

**Implementation:**
- All entities inherit from `BaseEntity` with `TenantId` property
- Controllers extract `TenantId` from JWT claims automatically
- Database indexes on `TenantId` for query performance
- Row-level security ensures data isolation

**Subscription Tiers:**
```
Trial (Free 30 days)     Basic ($49/mo)      Pro ($149/mo)       Enterprise (Custom)
─────────────────────    ──────────────      ─────────────       ──────────────────
• 5 Users                • 20 Users          • 100 Users         • Unlimited Users
• 50 Equipment           • 200 Equipment     • 1000 Equipment    • Unlimited Equipment
• Basic Reports          • Advanced Reports  • All Features      • Custom Features
• Email Support          • Priority Support  • 24/7 Support      • Dedicated Support
```

---

## 🔧 Microservices Documentation

### 1️⃣ Identity Service (Authentication & Authorization)

**Port:** 5164 | **Database:** GMAO_Identity (SQL Server) | **Tech:** ASP.NET Core Identity + JWT

#### 📌 Responsibilities

- User registration and authentication
- JWT token generation and validation
- Role-based access control (Admin, Manager, Technician, User)
- Multi-tenant management
- Account security (lockout, password policies)
- Event consumption for audit logging

#### 🔌 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `POST` | `/api/auth/register` | Register new user | ❌ Public |
| `POST` | `/api/auth/login` | Authenticate and get JWT token | ❌ Public |
| `GET` | `/api/auth/me` | Get current user profile | ✅ Required |
| `PUT` | `/api/auth/profile` | Update user profile | ✅ Required |
| `POST` | `/api/auth/change-password` | Change user password | ✅ Required |
| `GET` | `/api/auth/admin/users` | Get all users (admin only) | ✅ Admin |
| `DELETE` | `/api/auth/admin/users/{id}` | Delete user (admin only) | ✅ Admin |

#### 🗃️ Data Model

```csharp
User (inherits IdentityUser)
├── Id (Guid)
├── FirstName, LastName
├── Email (unique, required)
├── PhoneNumber
├── ProfilePicture
├── TenantId (Guid) → Tenant
├── IsActive (bool)
├── CreatedAt, UpdatedAt
└── Roles (Many-to-Many)

Tenant
├── Id (Guid)
├── Name (required)
├── SubscriptionPlan (Trial/Basic/Pro/Enterprise)
├── MaxUsers, MaxEquipment
├── IsActive (bool)
└── CreatedAt, ExpiresAt
```

#### 🔐 JWT Token Structure

```json
{
  "sub": "user-guid",
  "email": "user@example.com",
  "name": "John Doe",
  "TenantId": "tenant-guid",
  "role": ["User", "Admin"],
  "nbf": 1644000000,
  "exp": 1644003600,
  "iat": 1644000000,
  "iss": "GMAO2.0",
  "aud": "GMAO2.0-Users"
}
```

#### 📡 Events Consumed

- `equipment.created` → Logs equipment creation in audit trail

---

### 2️⃣ Equipment Service (Asset Management)

**Port:** 5279 | **Database:** GMAO_Equipment (SQL Server) | **Tech:** ASP.NET Core + EF Core

#### 📌 Responsibilities

- Complete asset/equipment lifecycle management
- Maintenance history tracking
- Equipment categorization and search
- Status management (Active, Inactive, Maintenance, Retired)
- QR code generation for asset tracking
- Event publishing on equipment changes

#### 🔌 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/equipment` | List all equipment (with filters) | ✅ Required |
| `GET` | `/api/equipment/{id}` | Get equipment details | ✅ Required |
| `POST` | `/api/equipment` | Create new equipment | ✅ Required |
| `PUT` | `/api/equipment/{id}` | Update equipment | ✅ Required |
| `DELETE` | `/api/equipment/{id}` | Delete equipment (soft delete) | ✅ Required |
| `GET` | `/api/equipment/stats` | Get equipment statistics | ✅ Required |
| `GET` | `/api/equipment/health` | Service health check | ❌ Public |

#### 🗃️ Data Model

```csharp
Equipment (inherits BaseEntity)
├── Id (Guid)
├── TenantId (Guid)
├── Name (required, max 200 chars)
├── Description
├── SerialNumber (unique)
├── Model, Manufacturer
├── PurchaseDate, PurchasePrice
├── Status (Active/Inactive/Maintenance/Retired)
├── Location, Category
├── LastMaintenanceDate, NextMaintenanceDate
├── Notes
├── IsDeleted (soft delete)
└── CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
```

#### 📊 Query Features

- **Filter by Status:** `GET /api/equipment?status=Active`
- **Filter by Category:** `GET /api/equipment?category=Machinery`
- **Search:** `GET /api/equipment?search=pump` (searches Name, Description, SerialNumber)
- **Statistics:** Total, Active, Maintenance, Retired counts

#### 📡 Events Published

- `equipment.created` → Triggers notifications and audit logging
- `equipment.updated` → Tracks equipment modifications (planned)
- `equipment.deleted` → Records equipment removal (planned)

---

### 3️⃣ WorkOrder Service (Maintenance Task Management)

**Port:** 5280 | **Database:** GMAO_WorkOrder (SQL Server) | **Tech:** ASP.NET Core + EF Core

#### 📌 Responsibilities

- Work order creation and lifecycle management
- Task assignment to technicians
- Priority and status tracking
- Time and progress tracking
- Maintenance scheduling
- Event publishing for notifications

#### 🔌 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/workorder` | List all work orders (with filters) | ✅ Required |
| `GET` | `/api/workorder/{id}` | Get work order details | ✅ Required |
| `POST` | `/api/workorder` | Create new work order | ✅ Required |
| `PUT` | `/api/workorder/{id}` | Update work order | ✅ Required |
| `DELETE` | `/api/workorder/{id}` | Delete work order (soft delete) | ✅ Required |
| `PUT` | `/api/workorder/{id}/assign` | Assign to technician | ✅ Manager+ |
| `PUT` | `/api/workorder/{id}/complete` | Mark as completed | ✅ Required |
| `GET` | `/api/workorder/stats` | Get work order statistics | ✅ Required |

#### 🗃️ Data Model

```csharp
WorkOrder (inherits BaseEntity)
├── Id (Guid)
├── TenantId (Guid)
├── Title (required, max 200 chars)
├── Description
├── EquipmentId (Guid, optional) → Equipment in Equipment Service
├── Status (enum: Pending/InProgress/Completed/Cancelled)
├── Priority (enum: Low/Medium/High/Critical)
├── AssignedToUserId (Guid, optional)
├── DueDate, CompletedDate
├── EstimatedHours, ActualHours
├── Notes
├── IsDeleted (soft delete)
└── CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
```

#### 📊 Status Flow

```
Pending → InProgress → Completed
   │           │
   └───────────┴──────→ Cancelled
```

#### 📡 Events Published

- `workorder.created` → Sends notification to managers
- `workorder.assigned` → Notifies assigned technician
- `workorder.completed` → Updates analytics and closes notifications

---

### 4️⃣ Notification Service (Real-Time Alerts)

**Port:** 5281 | **Database:** Notifications (MongoDB) | **Tech:** ASP.NET Core + MongoDB Driver

#### 📌 Responsibilities

- Event-driven notification processing
- Multi-channel delivery (Email, SMS, Push - planned)
- Notification history and audit trail
- Real-time alerts to users
- Event logging for compliance

#### 🔌 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/notifications` | List user's notifications | ✅ Required |
| `GET` | `/api/notifications/{id}` | Get notification details | ✅ Required |
| `PUT` | `/api/notifications/{id}/read` | Mark notification as read | ✅ Required |
| `DELETE` | `/api/notifications/{id}` | Delete notification | ✅ Required |
| `GET` | `/api/notifications/unread-count` | Count unread notifications | ✅ Required |

#### 🗃️ Data Model (MongoDB Document)

```javascript
{
  "_id": "ObjectId",
  "tenantId": "guid",
  "userId": "guid",
  "type": "Info|Warning|Error|Success",
  "title": "string",
  "message": "string",
  "routingKey": "equipment.created",
  "isRead": false,
  "createdAt": "ISODate",
  "metadata": {
    "equipmentId": "guid",
    "equipmentName": "Hydraulic Pump #5"
  }
}
```

#### 📡 Events Consumed

- `equipment.#` → All equipment events (created, updated, deleted)
- `workorder.#` → All work order events (created, assigned, completed)
- Wildcard pattern matching for flexible subscription

#### 🔔 Notification Types

| Event | Title | Recipients |
|-------|-------|-----------|
| `equipment.created` | "New Equipment Added" | Managers, Admins |
| `workorder.created` | "New Work Order Created" | Managers, Admins |
| `workorder.assigned` | "Work Order Assigned to You" | Assigned Technician |
| `workorder.completed` | "Work Order Completed" | Creator, Managers |

---

### 5️⃣ API Gateway (YARP Reverse Proxy)

**Port:** 5000 (HTTP), 5001 (HTTPS) | **Tech:** ASP.NET Core + YARP

#### 📌 Responsibilities

- Single entry point for all client requests
- Request routing to appropriate microservices
- Path transformation (`/equipment/*` → `/api/*`)
- CORS policy management
- Load balancing across service instances
- Health check aggregation

#### 🔀 Route Configuration

| Client Path | Target Service | Target Path | Port |
|-------------|----------------|-------------|------|
| `/identity/*` | Identity Service | `/api/*` | 5164 |
| `/equipment/*` | Equipment Service | `/api/*` | 5279 |
| `/workorder/*` | WorkOrder Service | `/api/*` | 5280 |
| `/notifications/*` | Notification Service | `/api/*` | 5281 |

#### 🏥 Health Check Endpoint

**GET** `/health` returns:
```json
{
  "status": "healthy",
  "service": "API Gateway",
  "timestamp": "2026-02-17T10:30:00Z",
  "version": "2.0",
  "routes": [
    "/identity/* → Identity Service (port 5164)",
    "/equipment/* → Equipment Service (port 5279)",
    "/workorder/* → WorkOrder Service (port 5280)",
    "/notifications/* → Notification Service (port 5281)"
  ],
  "services": {
    "identity": "http://localhost:5164",
    "equipment": "http://localhost:5279",
    "workOrder": "http://localhost:5280",
    "notifications": "http://localhost:5281"
  }
}
```

---

## 💻 Technology Stack

### Backend Technologies

<table>
<tr>
<td width="50%">

#### Core Framework
- **ASP.NET Core 8.0 / 9.0** - High-performance web framework
- **C# 12** - Latest language features
- **Entity Framework Core** - ORM for SQL Server
- **MongoDB Driver** - Document database access
- **MediatR** - CQRS pattern implementation (prepared)

#### Authentication & Security
- **ASP.NET Identity** - User management
- **JWT Bearer Authentication** - Stateless tokens
- **BCrypt** - Password hashing
- **HTTPS/TLS** - Transport security

</td>
<td width="50%">

#### Messaging & Events
- **RabbitMQ.Client** - Message broker client
- **Topic Exchange** - Event routing pattern
- **Pub/Sub Pattern** - Event-driven architecture

#### Architecture Patterns
- **Clean Architecture** - Domain-centric design
- **CQRS** - Command Query Responsibility Segregation
- **Repository Pattern** - Data access abstraction (prepared)
- **Dependency Injection** - Loose coupling
- **Event Sourcing** - Event-driven state management

</td>
</tr>
</table>

### Database Technologies

| Technology | Version | Usage | Purpose |
|------------|---------|-------|---------|
| **SQL Server** | 2022 | Primary | Transactional data (Identity, Equipment, WorkOrder) |
| **MongoDB** | 7.0 | Secondary | Document storage (Notifications, Logs) |
| **Redis** | 7.0 | Planned | Caching, session storage, rate limiting |
| **PostgreSQL** | 15 | Planned | Time-series data for analytics |

### Infrastructure & DevOps

<table>
<tr>
<td width="50%">

#### Containerization
- **Docker** 24.0 - Container runtime
- **Docker Compose** - Multi-container orchestration
- **Dockerfile** - Container image definitions (planned)

#### API Gateway
- **YARP** - Yet Another Reverse Proxy
- **Load Balancing** - Request distribution
- **Service Discovery** - Dynamic routing

</td>
<td width="50%">

#### Monitoring & Logging
- **Serilog** - Structured logging (planned)
- **Prometheus** - Metrics collection (planned)
- **Grafana** - Visualization dashboards (planned)
- **ELK Stack** - Log aggregation (planned)

#### Development Tools
- **Swagger/OpenAPI** - API documentation
- **Visual Studio 2022** - IDE
- **Postman** - API testing

</td>
</tr>
</table>

### Architecture & Design Patterns

```
┌─────────────────────────────────────────────────────────────┐
│                    DESIGN PATTERNS USED                      │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  🏛️  Architectural Patterns                                 │
│      • Microservices Architecture                           │
│      • Event-Driven Architecture                            │
│      • Clean Architecture                                   │
│      • Domain-Driven Design (DDD)                           │
│                                                              │
│  🔧  Behavioral Patterns                                     │
│      • CQRS (Command Query Responsibility Segregation)      │
│      • Mediator Pattern (MediatR)                           │
│      • Observer Pattern (Event Publishing)                  │
│                                                              │
│  🏗️  Structural Patterns                                     │
│      • Repository Pattern                                   │
│      • Dependency Injection                                 │
│      • API Gateway Pattern                                  │
│      • Database per Service                                 │
│                                                              │
│  🔐  Security Patterns                                       │
│      • JWT Token-Based Authentication                       │
│      • Role-Based Access Control (RBAC)                     │
│      • Multi-Tenant Data Isolation                          │
│      • Soft Delete Pattern                                  │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## 🚀 Quick Start

### Prerequisites

Ensure you have the following installed:

| Tool | Version | Download |
|------|---------|----------|
| **.NET SDK** | 8.0 or 9.0 | [dotnet.microsoft.com](https://dotnet.microsoft.com/) |
| **Docker Desktop** | Latest | [docker.com](https://www.docker.com/) |
| **Visual Studio 2022** | Community+ | [visualstudio.com](https://visualstudio.microsoft.com/) |
| **SQL Server Management Studio** | Latest | [microsoft.com/ssms](https://docs.microsoft.com/sql/ssms/) |
| **Git** | Latest | [git-scm.com](https://git-scm.com/) |

### Installation Steps

#### 1️⃣ Clone the Repository

```bash
git clone https://github.com/yourusername/GMAO-2.0.git
cd GMAO-2.0
```

#### 2️⃣ Configure Environment Variables

```bash
# Copy example environment file
cp .env.example .env

# Edit .env with your settings (optional for local development)
notepad .env  # Windows
nano .env     # Linux/Mac
```

#### 3️⃣ Start Infrastructure Services

```bash
# Start SQL Server, MongoDB, Redis, RabbitMQ
docker-compose up -d

# Verify containers are running
docker ps

# Expected output:
# - gmao-sqlserver  (port 1433)
# - gmao-mongodb    (port 27017)
# - gmao-redis      (port 6379)
# - gmao-rabbitmq   (ports 5672, 15672)
```

#### 4️⃣ Apply Database Migrations

```bash
# Identity Service migrations
cd src/Services/Identity/Identity.Infrastructure
dotnet ef database update --startup-project ../Identity.API

# Equipment Service migrations
cd ../../Equipment/Equipment.Infrastructure
dotnet ef database update --startup-project ../Equipment.API

# WorkOrder Service migrations
cd ../../WorkOrder/WorkOrder.Infrastructure
dotnet ef database update --startup-project ../WorkOrder.API
```

#### 5️⃣ Run Microservices

**Option A: Using Visual Studio**

1. Open `src/GMAO2.0.sln` in Visual Studio 2022
2. Right-click solution → **Set Startup Projects**
3. Select **Multiple startup projects**
4. Set these to **Start**:
   - `ApiGateway`
   - `Identity.API`
   - `Equipment.API`
   - `WorkOrder.API`
   - `Notification.API`
5. Press **F5** or click **Start**

**Option B: Using Command Line (Multiple Terminals)**

```bash
# Terminal 1: API Gateway
cd src/ApiGateway
dotnet run

# Terminal 2: Identity Service
cd src/Services/Identity/Identity.API
dotnet run

# Terminal 3: Equipment Service
cd src/Services/Equipment/Equipment.API
dotnet run

# Terminal 4: WorkOrder Service
cd src/Services/WorkOrder/WorkOrder.API
dotnet run

# Terminal 5: Notification Service
cd src/Services/Notification/Notification.API
dotnet run
```

#### 6️⃣ Verify Installation

**Check Service Health:**

```bash
# API Gateway
curl http://localhost:5000/health

# Identity Service
curl http://localhost:5164/api/auth/health

# Equipment Service
curl http://localhost:5279/api/equipment/health

# WorkOrder Service
curl http://localhost:5280/api/workorder/health
```

**Access Management Interfaces:**

- **API Gateway:** http://localhost:5000/health
- **Swagger UI (Equipment):** http://localhost:5279/swagger
- **RabbitMQ Management:** http://localhost:15672 (guest/guest)
- **SQL Server:** `localhost,1433` (sa / YourStrong@Passw0rd)
- **MongoDB:** `localhost:27017` (root / mongopassword123)

### Testing the System

#### 1️⃣ Register a New User

```bash
curl -X POST http://localhost:5000/identity/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "password": "Test@1234",
    "confirmPassword": "Test@1234"
  }'
```

#### 2️⃣ Login and Get JWT Token

```bash
curl -X POST http://localhost:5000/identity/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "Test@1234"
  }'
```

Save the returned `token` for subsequent requests.

#### 3️⃣ Create Equipment (Authenticated)

```bash
curl -X POST http://localhost:5000/equipment/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Hydraulic Pump #5",
    "description": "Main hydraulic pump for production line",
    "serialNumber": "HYD-2024-001",
    "manufacturer": "Bosch Rexroth",
    "model": "A10VSO",
    "status": "Active",
    "category": "Hydraulics",
    "location": "Production Floor - Section A",
    "purchaseDate": "2024-01-15",
    "purchasePrice": 15000.00
  }'
```

#### 4️⃣ Create Work Order

```bash
curl -X POST http://localhost:5000/workorder/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Preventive Maintenance - Hydraulic Pump",
    "description": "Quarterly preventive maintenance inspection",
    "equipmentId": "EQUIPMENT_ID_FROM_STEP_3",
    "priority": "Medium",
    "dueDate": "2026-03-01"
  }'
```

#### 5️⃣ Check Notifications

```bash
curl -X GET http://localhost:5000/notifications/notifications \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

You should see notifications for the equipment and work order creation!

---

## ✨ Features Implemented

### ✅ Currently Available

<table>
<tr>
<td width="50%">

#### 🏗️ Core Infrastructure
- ✅ Microservices architecture with 5 services
- ✅ YARP API Gateway with routing
- ✅ Docker Compose for local development
- ✅ RabbitMQ event-driven messaging
- ✅ Multi-database architecture (SQL + MongoDB)

#### 🔐 Security & Authentication
- ✅ JWT token-based authentication
- ✅ ASP.NET Identity integration
- ✅ Role-based authorization
- ✅ Multi-tenant data isolation
- ✅ Password policies and lockout

</td>
<td width="50%">

#### 📦 Business Features
- ✅ User registration and login
- ✅ Equipment CRUD operations
- ✅ Work order management
- ✅ Real-time notifications
- ✅ Tenant subscription management
- ✅ Audit trail (Created/Updated tracking)

#### 🔧 Technical Features
- ✅ Clean Architecture structure
- ✅ Soft delete pattern
- ✅ Event publishing/consuming
- ✅ Swagger API documentation
- ✅ Health check endpoints
- ✅ CORS configuration

</td>
</tr>
</table>

### 🚧 In Progress

- 🔄 Repository pattern implementation
- 🔄 CQRS with MediatR handlers
- 🔄 Input validation with FluentValidation
- 🔄 Global exception handling
- 🔄 Structured logging with Serilog
- 🔄 Unit and integration tests

---

## 🗺️ Development Roadmap

### Phase 1: Foundation ✅ **COMPLETED**
**Timeline:** Weeks 1-4

- ✅ Infrastructure setup (Docker, databases)
- ✅ Microservices scaffolding
- ✅ API Gateway configuration
- ✅ Authentication system
- ✅ Event-driven communication

**Deliverables:**
- 5 microservices operational
- JWT authentication working
- RabbitMQ event flow established
- Docker Compose environment

---

### Phase 2: Core Features 🚧 **IN PROGRESS**
**Timeline:** Weeks 5-8 (Current)

#### Week 5-6: Code Quality & Architecture
- [ ] Implement Repository pattern across all services
- [ ] Complete Application layer (CQRS handlers)
- [ ] Add FluentValidation for input validation
- [ ] Implement global exception handling middleware
- [ ] Add structured logging (Serilog)
- [ ] Create base test infrastructure

#### Week 7-8: Business Logic Enhancement
- [ ] Inventory management service
- [ ] Planning/scheduling service
- [ ] Advanced work order features (checklists, time tracking)
- [ ] Equipment QR code generation
- [ ] Dashboard with statistics

**Deliverables:**
- Robust error handling and validation
- Test coverage > 60%
- 2 additional services operational
- Enhanced business capabilities

---

### Phase 3: Advanced Features 📅 **PLANNED**
**Timeline:** Weeks 9-12

#### Security & Performance
- [ ] Implement Redis caching layer
- [ ] Add API rate limiting
- [ ] JWT refresh token mechanism
- [ ] API versioning (v1, v2)
- [ ] Correlation IDs for distributed tracing

#### Analytics & Reporting
- [ ] Analytics service with KPI calculations
- [ ] Report generation (PDF/Excel)
- [ ] Dashboard visualizations
- [ ] Pareto analysis for failure patterns
- [ ] MTBF, MTTR, OEE metrics

#### DevOps & Deployment
- [ ] Dockerfile for each service
- [ ] Kubernetes manifests and Helm charts
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Integration tests with Testcontainers
- [ ] Prometheus metrics and Grafana dashboards

**Deliverables:**
- Production-ready deployment
- Comprehensive monitoring
- Analytics dashboard
- 80%+ test coverage

---

### Phase 4: AI & Intelligence 🤖 **FUTURE**
**Timeline:** Weeks 13-16

- [ ] Python FastAPI AI service
- [ ] LSTM model for failure prediction
- [ ] Anomaly detection (Isolation Forest)
- [ ] Remaining Useful Life (RUL) calculation
- [ ] Intelligent scheduling (Genetic Algorithm)
- [ ] NLP chatbot for maintenance queries

**Deliverables:**
- AI service integrated
- Predictive maintenance models
- Smart scheduling engine
- Chatbot interface

---

### Phase 5: Frontend & Mobile 📱 **FUTURE**
**Timeline:** Weeks 17-20

- [ ] React 18 web application
- [ ] Material-UI design system
- [ ] Redux Toolkit state management
- [ ] React Query for API calls
- [ ] Real-time notifications (SignalR)
- [ ] React Native mobile app (iOS/Android)

**Deliverables:**
- Responsive web application
- Mobile app prototype
- Progressive Web App (PWA)

---

### Phase 6: Enterprise Features 🏢 **FUTURE**
**Timeline:** Weeks 21-24

- [ ] Billing service with Stripe integration
- [ ] Subscription management portal
- [ ] White-label customization
- [ ] ERP connectors (SAP, Odoo, Sage)
- [ ] Document management with OCR
- [ ] BPMN workflow engine
- [ ] Blockchain audit trail (POC)

**Deliverables:**
- SaaS-ready platform
- Enterprise integrations
- Advanced document management

---

## 👥 Team

<div align="center">

### 🎓 Development Team

</div>

<table>
<tr>
<td align="center" width="50%">

<img src="https://via.placeholder.com/150" alt="Wassim" style="border-radius: 50%; width: 150px; height: 150px;">

### **Wassim BEN AMOR**
**Lead Developer** | 3rd Year Computer Science

[![GitHub](https://img.shields.io/badge/GitHub-181717?logo=github&logoColor=white)](https://github.com/wassimbenAmor)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2?logo=linkedin&logoColor=white)](https://linkedin.com/in/wassimbenamor)
[![Email](https://img.shields.io/badge/Email-D14836?logo=gmail&logoColor=white)](mailto:wassim.benamor@iit.tn)

**Responsibilities:**
- System architecture design
- Backend microservices development
- Database design and migrations
- Event-driven architecture
- API Gateway configuration
- DevOps and infrastructure

**Technologies:**
- ASP.NET Core 8/9, C# 12
- Entity Framework Core
- RabbitMQ, SQL Server, MongoDB
- Docker, YARP, JWT

</td>
<td align="center" width="50%">

<img src="https://via.placeholder.com/150" alt="Abderrahmen" style="border-radius: 50%; width: 150px; height: 150px;">

### **Abderrahmen**
**Technical Advisor** | 4th Year Computer Science

[![GitHub](https://img.shields.io/badge/GitHub-181717?logo=github&logoColor=white)](https://github.com/abderrahmen)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2?logo=linkedin&logoColor=white)](https://linkedin.com/in/abderrahmen)

**Contributions:**
- Architecture review and best practices
- Code quality improvement guidance
- Testing strategy and implementation
- Performance optimization advice
- Security audit and recommendations
- Mentorship and knowledge transfer

**Expertise:**
- Clean Architecture patterns
- CQRS and DDD
- Microservices best practices
- Cloud-native applications
- .NET performance tuning

</td>
</tr>
</table>

<div align="center">

### 🏫 Academic Supervision

</div>

<table align="center">
<tr>
<td align="center">

### **M. Fahmi KALLEL**
**Academic Supervisor**

Institut International de Technologie Sfax

📧 fahmi.kallel@iit.tn

</td>
<td align="center">

### **EDI Solutions**
**Industrial Partner**

Sfax, Tunisia

🌐 [edisolutions.tn](https://edisolutions.tn)

</td>
</tr>
</table>

---

## 📚 Project Context

<div align="center">

### 🎓 End-of-Studies Project (PFE)

**Academic Year:** 2025-2026
**Duration:** 6 months (February - August 2026)
**Institution:** Institut International de Technologie Sfax
**Degree:** Bachelor in Computer Science
**Field:** Software Engineering & Cloud Computing

</div>

### 📋 Project Information

| Aspect | Details |
|--------|---------|
| **Project Type** | End-of-Studies Project (PFE - Projet de Fin d'Études) |
| **Domain** | Industrial Maintenance Management (GMAO/CMMS) |
| **Approach** | Agile Development with 2-week sprints |
| **Target Industry** | Manufacturing, Industrial Operations |
| **Expected Users** | Maintenance Managers, Technicians, Administrators |
| **Deployment Model** | Cloud-native SaaS (Multi-tenant) |

### 🎯 Learning Objectives

Through this project, we aim to demonstrate proficiency in:

✅ **Modern Software Architecture**
- Microservices architecture design and implementation
- Event-driven architecture with message brokers
- Clean Architecture and Domain-Driven Design
- API Gateway pattern and service orchestration

✅ **Backend Development**
- ASP.NET Core web APIs
- Entity Framework Core and data modeling
- Authentication and authorization (JWT, Identity)
- Multi-tenancy implementation

✅ **Database Management**
- Relational databases (SQL Server) design
- NoSQL databases (MongoDB) for documents
- Database migrations and version control
- Query optimization and indexing

✅ **DevOps & Cloud**
- Containerization with Docker
- Infrastructure as Code
- CI/CD pipeline design
- Monitoring and logging

✅ **Software Engineering Practices**
- SOLID principles
- Design patterns
- Test-driven development
- Code reviews and documentation

### 📖 Documentation

- **📘 Technical Documentation:** [docs/architecture/](docs/architecture/)
- **📗 API Documentation:** [Swagger UI](http://localhost:5000/swagger) (when running)
- **📕 Development Guide:** [CLAUDE.md](CLAUDE.md)
- **📙 Database Schema:** [docs/database/](docs/database/)
- **📔 User Manual:** [docs/user-guides/](docs/user-guides/) (planned)

---

## 📊 Project Metrics

### Current Implementation Status

<div align="center">

```
┌─────────────────────────────────────────────────────────┐
│                 PROJECT COMPLETION                       │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  Infrastructure Setup        ████████████ 100%  ✅      │
│  Core Microservices          ████████░░░  80%   🚧      │
│  Event-Driven Architecture   ████████░░░  80%   🚧      │
│  Authentication & Security   ████████░░░  75%   🚧      │
│  Business Logic              ██████░░░░░  60%   🚧      │
│  Testing & Quality           ██░░░░░░░░░  20%   📅      │
│  DevOps & Deployment         ████░░░░░░░  40%   📅      │
│  Frontend Application        ░░░░░░░░░░░   0%   📅      │
│  AI/ML Features              ░░░░░░░░░░░   0%   📅      │
│                                                          │
│  OVERALL PROGRESS:           ████████░░░  45%           │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

</div>

### Code Statistics

| Metric | Value | Target |
|--------|-------|--------|
| **Total C# Files** | 106 | - |
| **Microservices** | 5 (4 + Gateway) | 12 |
| **API Endpoints** | ~40 | 150+ |
| **Database Tables** | 15+ | 50+ |
| **Event Types** | 5 | 20+ |
| **Test Coverage** | 0% | 80% |
| **Lines of Code** | ~8,000 | ~30,000 |

---

## 🛡️ License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

```
MIT License

Copyright (c) 2026 Wassim BEN AMOR

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.
```

---

## 🙏 Acknowledgments

Special thanks to:

- **Institut International de Technologie Sfax** for academic support and resources
- **EDI Solutions** for industrial mentorship and real-world insights
- **M. Fahmi KALLEL** for project supervision and guidance
- **Abderrahmen** for technical mentorship and code reviews
- **Microsoft** for excellent .NET ecosystem and documentation
- **Open Source Community** for amazing libraries and tools

### Technologies & Libraries Used

- ASP.NET Core, Entity Framework Core, ASP.NET Identity
- RabbitMQ, SQL Server, MongoDB, Redis
- Docker, YARP, Swagger/OpenAPI
- And many more open-source packages

---

## 📞 Contact & Support

<div align="center">

### 💬 Get in Touch

**Technical Questions:** Open an issue on [GitHub](https://github.com/wassimbenAmor/GMAO-2.0/issues)
**Email:** wassim.benamor@iit.tn
**LinkedIn:** [Wassim Ben Amor](https://linkedin.com/in/wassimbenamor)

### 🌟 Star This Project

If you find this project interesting, please consider giving it a ⭐ on GitHub!

</div>

---

<div align="center">

## 📸 Screenshots

_Screenshots will be added as the frontend application is developed_

---

**Made with ❤️ and ☕ by Wassim BEN AMOR & Abderrahmen**

**Institut International de Technologie Sfax | February 2026**

[![GitHub Stars](https://img.shields.io/github/stars/wassimbenAmor/GMAO-2.0?style=social)](https://github.com/wassimbenAmor/GMAO-2.0)
[![GitHub Forks](https://img.shields.io/github/forks/wassimbenAmor/GMAO-2.0?style=social)](https://github.com/wassimbenAmor/GMAO-2.0/fork)
[![GitHub Watchers](https://img.shields.io/github/watchers/wassimbenAmor/GMAO-2.0?style=social)](https://github.com/wassimbenAmor/GMAO-2.0)

**© 2026 GMAO 2.0. All rights reserved.**

</div>
