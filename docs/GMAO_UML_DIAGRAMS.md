# GMAO 2.0 - UML DIAGRAMS
## Complete Architecture Design with PlantUML

**Project:** GMAO 2.0  
**Student:** Abderrahmen REKIK  
**Date:** February 9, 2026

---

## 📋 TABLE OF CONTENTS

1. [Use Case Diagrams](#use-case-diagrams)
2. [Class Diagrams](#class-diagrams)
3. [Sequence Diagrams](#sequence-diagrams)
4. [Component Diagrams](#component-diagrams)
5. [Deployment Diagrams](#deployment-diagrams)
6. [Activity Diagrams](#activity-diagrams)
7. [State Diagrams](#state-diagrams)

---

## 🎭 USE CASE DIAGRAMS

### Main System Use Case Diagram

```plantuml
@startuml GMAO_Main_Use_Cases

left to right direction
skinparam packageStyle rectangle

actor "Technicien" as Tech
actor "Manager" as Manager
actor "Administrateur" as Admin
actor "Super Admin" as SuperAdmin
actor "Système IA" as AI

rectangle "GMAO 2.0 System" {
  
  package "Gestion des Équipements" {
    usecase (Créer Équipement) as UC1
    usecase (Modifier Équipement) as UC2
    usecase (Consulter Équipement) as UC3
    usecase (Supprimer Équipement) as UC4
    usecase (Attacher Documents) as UC5
    usecase (Voir Historique) as UC6
  }
  
  package "Gestion des Bons de Travail" {
    usecase (Créer Bon de Travail) as UC10
    usecase (Assigner Technicien) as UC11
    usecase (Exécuter Travail) as UC12
    usecase (Clôturer Bon) as UC13
    usecase (Suivre Progression) as UC14
  }
  
  package "Gestion de Stock" {
    usecase (Gérer Pièces) as UC20
    usecase (Enregistrer Entrée/Sortie) as UC21
    usecase (Créer Demande Achat) as UC22
    usecase (Consulter Stock) as UC23
  }
  
  package "Planning et Ordonnancement" {
    usecase (Planifier Maintenance) as UC30
    usecase (Optimiser Planning) as UC31
    usecase (Gérer Calendrier) as UC32
    usecase (Assigner Ressources) as UC33
  }
  
  package "Intelligence Artificielle" {
    usecase (Prédire Pannes) as UC40
    usecase (Détecter Anomalies) as UC41
    usecase (Recommander Actions) as UC42
    usecase (Calculer RUL) as UC43
  }
  
  package "Analytics et Reporting" {
    usecase (Consulter Dashboards) as UC50
    usecase (Générer Rapports) as UC51
    usecase (Analyser KPIs) as UC52
    usecase (Exporter Données) as UC53
  }
  
  package "Administration Système" {
    usecase (Gérer Utilisateurs) as UC60
    usecase (Configurer Système) as UC61
    usecase (Gérer Tenants) as UC62
    usecase (Consulter Audit) as UC63
  }
  
  package "Gestion Multi-Tenant" {
    usecase (Créer Tenant) as UC70
    usecase (Configurer Abonnement) as UC71
    usecase (Gérer Facturation) as UC72
    usecase (Personnaliser Branding) as UC73
  }
}

' Technicien relationships
Tech --> UC3
Tech --> UC12
Tech --> UC14
Tech --> UC23

' Manager relationships
Manager --> UC1
Manager --> UC2
Manager --> UC3
Manager --> UC10
Manager --> UC11
Manager --> UC14
Manager --> UC20
Manager --> UC30
Manager --> UC50
Manager --> UC51
Manager --> UC52

' Admin relationships
Admin --> UC60
Admin --> UC61
Admin --> UC63

' Super Admin relationships
SuperAdmin --> UC62
SuperAdmin --> UC70
SuperAdmin --> UC71
SuperAdmin --> UC72
SuperAdmin --> UC73

' AI System relationships
AI --> UC40
AI --> UC41
AI --> UC42
AI --> UC43
AI --> UC31

' Include relationships
UC12 ..> UC21 : <<include>>
UC10 ..> UC33 : <<include>>
UC30 ..> UC31 : <<extend>>
UC1 ..> UC5 : <<extend>>

@enduml
```

### Equipment Management - Detailed Use Cases

```plantuml
@startuml Equipment_Management_Detailed

left to right direction

actor "Manager" as Manager
actor "Technicien" as Tech
actor "Système IA" as AI

rectangle "Gestion des Équipements" {
  usecase (Créer Équipement) as Create
  usecase (Valider Données) as Validate
  usecase (Générer QR Code) as QR
  usecase (Calculer Criticité) as Criticality
  
  usecase (Modifier Équipement) as Update
  usecase (Consulter Équipement) as View
  usecase (Rechercher Équipement) as Search
  usecase (Filtrer Équipements) as Filter
  
  usecase (Attacher Documents) as AttachDoc
  usecase (Scanner Document OCR) as OCR
  
  usecase (Voir Historique Maintenance) as History
  usecase (Voir Graphiques) as Charts
  
  usecase (Supprimer Équipement) as Delete
  usecase (Archiver Équipement) as Archive
}

Manager --> Create
Manager --> Update
Manager --> Delete
Tech --> View
Tech --> Search
Manager --> Search

Create ..> Validate : <<include>>
Create ..> QR : <<include>>
Create ..> Criticality : <<include>>

AttachDoc ..> OCR : <<extend>>
View ..> History : <<extend>>
View ..> Charts : <<extend>>
Delete ..> Archive : <<include>>

AI --> Criticality

@enduml
```

### Work Order Management - Detailed Use Cases

```plantuml
@startuml WorkOrder_Management

left to right direction

actor "Manager" as Manager
actor "Technicien" as Tech
actor "Système de Notification" as Notif

rectangle "Gestion des Bons de Travail" {
  usecase (Créer Bon de Travail) as Create
  usecase (Sélectionner Équipement) as SelectEquip
  usecase (Définir Priorité) as Priority
  usecase (Estimer Durée) as EstimateDuration
  
  usecase (Assigner Technicien) as Assign
  usecase (Vérifier Compétences) as CheckSkills
  usecase (Vérifier Disponibilité) as CheckAvailability
  
  usecase (Exécuter Travail) as Execute
  usecase (Pointer Temps) as TimeTracking
  usecase (Consommer Pièces) as ConsumeParts
  usecase (Ajouter Photos) as AddPhotos
  usecase (Compléter Checklist) as Checklist
  
  usecase (Clôturer Bon) as Close
  usecase (Valider Travail) as Validate
  usecase (Mettre à Jour Stock) as UpdateStock
  
  usecase (Notifier Assignation) as NotifyAssign
  usecase (Notifier Clôture) as NotifyClose
}

Manager --> Create
Manager --> Assign
Tech --> Execute
Tech --> Close

Create ..> SelectEquip : <<include>>
Create ..> Priority : <<include>>
Create ..> EstimateDuration : <<extend>>

Assign ..> CheckSkills : <<include>>
Assign ..> CheckAvailability : <<include>>
Assign ..> NotifyAssign : <<include>>

Execute ..> TimeTracking : <<include>>
Execute ..> ConsumeParts : <<extend>>
Execute ..> AddPhotos : <<extend>>
Execute ..> Checklist : <<include>>

Close ..> Validate : <<include>>
Close ..> UpdateStock : <<include>>
Close ..> NotifyClose : <<include>>

Notif --> NotifyAssign
Notif --> NotifyClose

@enduml
```

---

## 🏗️ CLASS DIAGRAMS

### Domain Model - Core Entities

```plantuml
@startuml GMAO_Domain_Model

skinparam classAttributeIconSize 0

' Base Entity
abstract class BaseEntity {
  + Id: Guid
  + TenantId: Guid
  + CreatedAt: DateTime
  + CreatedBy: string
  + UpdatedAt: DateTime?
  + UpdatedBy: string?
  + IsDeleted: bool
  + DeletedAt: DateTime?
}

' Equipment Aggregate
class Equipment {
  + Name: string
  + SerialNumber: string
  + Description: string
  + Type: EquipmentType
  + Status: EquipmentStatus
  + CriticalityScore: int
  + InstallationDate: DateTime
  + WarrantyExpirationDate: DateTime?
  + PurchasePrice: decimal
  + CurrentValue: decimal
  --
  + AddMaintenanceRecord()
  + UpdateStatus()
  + CalculateCriticality()
  + AttachDocument()
}

enum EquipmentType {
  MECHANICAL
  ELECTRICAL
  HVAC
  IT
  PRODUCTION
  SAFETY
}

enum EquipmentStatus {
  OPERATIONAL
  MAINTENANCE
  BREAKDOWN
  STANDBY
  RETIRED
}

class Location {
  + Name: string
  + Building: string
  + Floor: string
  + Area: string
  + Coordinates: string?
}

class MaintenanceHistory {
  + EquipmentId: Guid
  + WorkOrderId: Guid
  + Date: DateTime
  + Type: MaintenanceType
  + Description: string
  + Cost: decimal
  + Duration: TimeSpan
  + TechnicianId: Guid
}

enum MaintenanceType {
  PREVENTIVE
  CORRECTIVE
  PREDICTIVE
  BREAKDOWN
  INSPECTION
}

' Work Order Aggregate
class WorkOrder {
  + Title: string
  + Description: string
  + Priority: Priority
  + Status: WorkOrderStatus
  + Type: WorkOrderType
  + ScheduledDate: DateTime
  + CompletedDate: DateTime?
  + EstimatedDuration: TimeSpan
  + ActualDuration: TimeSpan?
  + EstimatedCost: decimal
  + ActualCost: decimal?
  --
  + Assign(technicianId)
  + Start()
  + Complete()
  + Cancel()
  + AddTask()
  + UpdateProgress()
}

enum Priority {
  LOW
  MEDIUM
  HIGH
  CRITICAL
  EMERGENCY
}

enum WorkOrderStatus {
  CREATED
  ASSIGNED
  IN_PROGRESS
  ON_HOLD
  COMPLETED
  CANCELLED
  CLOSED
}

enum WorkOrderType {
  PREVENTIVE_MAINTENANCE
  CORRECTIVE_MAINTENANCE
  INSPECTION
  INSTALLATION
  REPAIR
  REPLACEMENT
}

class WorkOrderTask {
  + Title: string
  + Description: string
  + IsCompleted: bool
  + CompletedAt: DateTime?
  + CompletedBy: Guid?
  + EstimatedDuration: TimeSpan
  + ActualDuration: TimeSpan?
}

class WorkOrderChecklist {
  + ItemDescription: string
  + IsChecked: bool
  + CheckedBy: Guid?
  + CheckedAt: DateTime?
  + Notes: string?
}

' Inventory Aggregate
class SparePart {
  + PartNumber: string
  + Name: string
  + Description: string
  + Category: string
  + UnitOfMeasure: string
  + UnitPrice: decimal
  + MinimumStock: int
  + ReorderPoint: int
  + CurrentStock: int
  + Location: string
  --
  + IsLowStock(): bool
  + Reserve(quantity)
  + Release(quantity)
}

class StockMovement {
  + MovementType: MovementType
  + Quantity: int
  + UnitPrice: decimal
  + TotalCost: decimal
  + Date: DateTime
  + Reference: string
  + Notes: string
}

enum MovementType {
  IN
  OUT
  TRANSFER
  ADJUSTMENT
  RETURN
  CONSUMPTION
}

class Supplier {
  + Name: string
  + ContactPerson: string
  + Email: string
  + Phone: string
  + Address: string
  + Rating: decimal
  + IsActive: bool
}

' User Aggregate
class User {
  + Email: string
  + FirstName: string
  + LastName: string
  + PhoneNumber: string
  + Role: UserRole
  + IsActive: bool
  + LastLoginAt: DateTime?
  --
  + GetFullName(): string
  + HasPermission(permission): bool
}

enum UserRole {
  TECHNICIAN
  MANAGER
  ADMIN
  SUPER_ADMIN
}

class Technician {
  + EmployeeId: string
  + Skills: List<Skill>
  + Availability: Availability
  + CurrentWorkload: int
  + Rating: decimal
  --
  + CanHandle(workOrder): bool
  + IsAvailable(date): bool
}

class Skill {
  + Name: string
  + Level: SkillLevel
  + YearsExperience: int
}

enum SkillLevel {
  BEGINNER
  INTERMEDIATE
  ADVANCED
  EXPERT
}

' Maintenance Plan
class MaintenancePlan {
  + Name: string
  + Description: string
  + Type: PlanType
  + Frequency: Frequency
  + CronExpression: string?
  + CounterThreshold: int?
  + IsActive: bool
  + LastExecuted: DateTime?
  + NextExecution: DateTime?
  --
  + CalculateNextExecution()
  + GenerateWorkOrder()
}

enum PlanType {
  TIME_BASED
  COUNTER_BASED
  CONDITION_BASED
}

enum Frequency {
  DAILY
  WEEKLY
  MONTHLY
  QUARTERLY
  YEARLY
  CUSTOM
}

' Tenant (Multi-tenant)
class Tenant {
  + Name: string
  + Domain: string
  + SubscriptionPlan: SubscriptionPlan
  + IsActive: bool
  + TrialEndsAt: DateTime?
  + SubscriptionEndsAt: DateTime?
  + MaxUsers: int
  + MaxEquipment: int
  + Features: List<Feature>
  + BrandingConfig: BrandingConfig
}

enum SubscriptionPlan {
  BASIC
  PRO
  ENTERPRISE
}

class BrandingConfig {
  + LogoUrl: string
  + PrimaryColor: string
  + SecondaryColor: string
  + CompanyName: string
}

' Notification
class Notification {
  + Type: NotificationType
  + Title: string
  + Message: string
  + IsRead: bool
  + ReadAt: DateTime?
  + Priority: Priority
  + RecipientId: Guid
  + Data: string
}

enum NotificationType {
  WORK_ORDER_ASSIGNED
  WORK_ORDER_COMPLETED
  LOW_STOCK_ALERT
  EQUIPMENT_FAILURE
  MAINTENANCE_DUE
  PREDICTION_ALERT
  SYSTEM_NOTIFICATION
}

' Relationships
BaseEntity <|-- Equipment
BaseEntity <|-- Location
BaseEntity <|-- MaintenanceHistory
BaseEntity <|-- WorkOrder
BaseEntity <|-- WorkOrderTask
BaseEntity <|-- WorkOrderChecklist
BaseEntity <|-- SparePart
BaseEntity <|-- StockMovement
BaseEntity <|-- Supplier
BaseEntity <|-- User
BaseEntity <|-- Technician
BaseEntity <|-- MaintenancePlan
BaseEntity <|-- Tenant
BaseEntity <|-- Notification

Equipment "1" --> "1" Location : located at
Equipment "1" --> "0..*" MaintenanceHistory : has
Equipment "1" --> "0..*" WorkOrder : requires
Equipment "1" --> "0..*" MaintenancePlan : scheduled for

WorkOrder "1" --> "0..*" WorkOrderTask : contains
WorkOrder "1" --> "0..*" WorkOrderChecklist : has
WorkOrder "1" --> "1" Equipment : for
WorkOrder "1" --> "0..1" Technician : assigned to
WorkOrder "1" --> "0..*" StockMovement : consumes

SparePart "1" --> "0..*" StockMovement : tracks
SparePart "1" --> "1" Supplier : supplied by

User "1" <|-- "1" Technician
Technician "1" --> "0..*" Skill : has

MaintenancePlan "1" --> "1" Equipment : for

Tenant "1" --> "0..*" User : has
Tenant "1" --> "1" BrandingConfig : configured with

@enduml
```

### Clean Architecture Layers - Equipment Service

```plantuml
@startuml Equipment_Service_Architecture

skinparam packageStyle rectangle

package "API Layer" {
  class EquipmentController {
    - _mediator: IMediator
    --
    + GetAll(): Task<IActionResult>
    + GetById(id): Task<IActionResult>
    + Create(dto): Task<IActionResult>
    + Update(id, dto): Task<IActionResult>
    + Delete(id): Task<IActionResult>
  }
}

package "Application Layer" {
  
  package "Commands" {
    class CreateEquipmentCommand {
      + Name: string
      + SerialNumber: string
      + Type: EquipmentType
      + LocationId: Guid
    }
    
    class CreateEquipmentCommandHandler {
      - _repository: IEquipmentRepository
      - _unitOfWork: IUnitOfWork
      --
      + Handle(command): Task<Result<Guid>>
    }
    
    class CreateEquipmentCommandValidator {
      + Validate(command): ValidationResult
    }
  }
  
  package "Queries" {
    class GetEquipmentByIdQuery {
      + Id: Guid
    }
    
    class GetEquipmentByIdQueryHandler {
      - _repository: IEquipmentRepository
      --
      + Handle(query): Task<EquipmentDto>
    }
  }
  
  package "DTOs" {
    class EquipmentDto {
      + Id: Guid
      + Name: string
      + SerialNumber: string
      + Status: string
      + Location: LocationDto
    }
  }
  
  interface IEquipmentRepository {
    + GetByIdAsync(id): Task<Equipment>
    + GetAllAsync(): Task<List<Equipment>>
    + AddAsync(equipment): Task
    + UpdateAsync(equipment): Task
    + DeleteAsync(id): Task
  }
}

package "Domain Layer" {
  class Equipment {
    + Id: Guid
    + Name: string
    + SerialNumber: string
    + Type: EquipmentType
    + Status: EquipmentStatus
    --
    + UpdateStatus(status)
    + CalculateCriticality()
  }
  
  class EquipmentCreatedEvent {
    + EquipmentId: Guid
    + TenantId: Guid
    + CreatedAt: DateTime
  }
  
  interface IEquipmentDomainService {
    + CalculateCriticality(equipment): int
  }
}

package "Infrastructure Layer" {
  class EquipmentRepository {
    - _context: ApplicationDbContext
    --
    + GetByIdAsync(id): Task<Equipment>
    + AddAsync(equipment): Task
  }
  
  class ApplicationDbContext {
    + Equipment: DbSet<Equipment>
    + SaveChangesAsync(): Task<int>
  }
  
  class EquipmentConfiguration {
    + Configure(builder)
  }
}

' Relationships
EquipmentController --> CreateEquipmentCommand
EquipmentController --> GetEquipmentByIdQuery

CreateEquipmentCommand --> CreateEquipmentCommandHandler
CreateEquipmentCommandHandler --> IEquipmentRepository
CreateEquipmentCommandHandler --> Equipment

GetEquipmentByIdQuery --> GetEquipmentByIdQueryHandler
GetEquipmentByIdQueryHandler --> IEquipmentRepository
GetEquipmentByIdQueryHandler --> EquipmentDto

IEquipmentRepository <|.. EquipmentRepository
EquipmentRepository --> ApplicationDbContext
ApplicationDbContext --> EquipmentConfiguration

Equipment --> EquipmentCreatedEvent

@enduml
```

---

## 🔄 SEQUENCE DIAGRAMS

### Create Work Order with Auto-Assignment

```plantuml
@startuml Create_WorkOrder_Sequence

actor Manager
participant "API Gateway" as Gateway
participant "WorkOrder\nService" as WO
participant "Equipment\nService" as Equip
participant "Planning\nService" as Planning
participant "Notification\nService" as Notif
participant "RabbitMQ" as MQ
database "DB" as DB

Manager -> Gateway: POST /api/workorders
activate Gateway

Gateway -> WO: CreateWorkOrderCommand
activate WO

WO -> Equip: GET /api/equipment/{id}
activate Equip
Equip -> DB: Query Equipment
DB --> Equip: Equipment Data
Equip --> WO: Equipment Details
deactivate Equip

WO -> WO: Validate Command
WO -> WO: Calculate Priority

WO -> DB: Save WorkOrder
DB --> WO: WorkOrder Created

WO -> MQ: Publish WorkOrderCreatedEvent
activate MQ

MQ -> Planning: WorkOrderCreatedEvent
activate Planning
Planning -> Planning: Find Best Technician
Planning -> Planning: Check Availability
Planning -> WO: AssignTechnicianCommand
WO -> DB: Update WorkOrder
DB --> WO: Updated
Planning -> Notif: SendNotificationCommand
deactivate Planning

activate Notif
Notif -> Notif: Create Notification
Notif -> DB: Save Notification
Notif -> Notif: Send Email/SMS
deactivate Notif

deactivate MQ

WO --> Gateway: WorkOrder Created (201)
deactivate WO

Gateway --> Manager: Success Response
deactivate Gateway

@enduml
```

### AI Prediction Workflow

```plantuml
@startuml AI_Prediction_Workflow

participant "Scheduler" as Scheduler
participant "AI Service\n(Python)" as AI
participant "Equipment\nService" as Equip
participant "Analytics\nService" as Analytics
participant "Notification\nService" as Notif
participant "Planning\nService" as Planning
database "SQL DB" as SQLDB
database "Time Series DB\n(PostgreSQL)" as TSDB
database "ML Models" as Models

Scheduler -> AI: Run Daily Prediction
activate Scheduler
activate AI

AI -> TSDB: Fetch Sensor Data (last 30 days)
activate TSDB
TSDB --> AI: Time Series Data
deactivate TSDB

AI -> Equip: GET /api/equipment (active equipment)
activate Equip
Equip -> SQLDB: Query Equipment
SQLDB --> Equip: Equipment List
Equip --> AI: Equipment Data
deactivate Equip

loop For each equipment
  AI -> AI: Preprocess Data
  AI -> AI: Feature Engineering
  AI -> Models: Load LSTM Model
  activate Models
  Models --> AI: Model Loaded
  deactivate Models
  
  AI -> AI: Run Prediction
  AI -> AI: Calculate Confidence
  
  alt High Risk Detected (> 80%)
    AI -> AI: Generate Recommendation
    AI -> SQLDB: Save Prediction
    
    AI -> Notif: SendPredictionAlertCommand
    activate Notif
    Notif -> Notif: Create Alert
    Notif -> SQLDB: Save Notification
    Notif -> Notif: Send to Manager
    deactivate Notif
    
    AI -> Planning: CreatePreventiveMaintenanceCommand
    activate Planning
    Planning -> Planning: Schedule Work Order
    Planning -> SQLDB: Create Work Order
    deactivate Planning
  end
end

AI -> Analytics: UpdatePredictionMetricsCommand
activate Analytics
Analytics -> SQLDB: Update KPIs
deactivate Analytics

AI --> Scheduler: Prediction Complete
deactivate AI
deactivate Scheduler

@enduml
```

### User Authentication Flow (JWT)

```plantuml
@startuml Authentication_Flow

actor User
participant "React App" as React
participant "API Gateway" as Gateway
participant "Identity\nService" as Identity
database "Redis\nCache" as Redis
database "SQL DB" as DB

User -> React: Enter Credentials
activate React

React -> Gateway: POST /api/auth/login
activate Gateway

Gateway -> Identity: LoginCommand
activate Identity

Identity -> DB: Query User by Email
activate DB
DB --> Identity: User Data
deactivate DB

Identity -> Identity: Verify Password (BCrypt)

alt Password Valid
  Identity -> Identity: Generate JWT Token
  Identity -> Identity: Generate Refresh Token
  
  Identity -> Redis: Store Refresh Token
  activate Redis
  Redis --> Identity: Stored
  deactivate Redis
  
  Identity -> DB: Update LastLoginAt
  
  Identity --> Gateway: Tokens + User Data
  deactivate Identity
  
  Gateway --> React: 200 OK {token, refreshToken, user}
  deactivate Gateway
  
  React -> React: Store Tokens (localStorage)
  React -> React: Store User (Redux)
  React --> User: Redirect to Dashboard
  deactivate React
  
else Password Invalid
  Identity --> Gateway: 401 Unauthorized
  Gateway --> React: 401 Error
  React --> User: Show Error Message
end

@enduml
```

### Multi-Tenant Request Flow

```plantuml
@startuml MultiTenant_Request_Flow

actor User
participant "React App" as React
participant "API Gateway" as Gateway
participant "Auth\nMiddleware" as Auth
participant "Tenant\nMiddleware" as Tenant
participant "Equipment\nService" as Service
database "Redis" as Redis
database "SQL DB" as DB

User -> React: Request Equipment List
activate React

React -> Gateway: GET /api/equipment\n[Authorization: Bearer token]
activate Gateway

Gateway -> Auth: Validate JWT Token
activate Auth
Auth -> Auth: Extract Claims
Auth -> Redis: Check Token Blacklist
Redis --> Auth: Token Valid
Auth --> Gateway: User Context {userId, tenantId}
deactivate Auth

Gateway -> Tenant: Extract Tenant Info
activate Tenant
Tenant -> Tenant: Get TenantId from Claims
Tenant -> Redis: Get Tenant Config
Redis --> Tenant: Tenant Settings
Tenant --> Gateway: Tenant Context
deactivate Tenant

Gateway -> Service: GetEquipmentQuery\n{tenantId, userId}
activate Service

Service -> DB: SELECT * FROM Equipment\nWHERE TenantId = @tenantId\nAND IsDeleted = false
activate DB
DB --> Service: Equipment Data
deactivate DB

Service -> Service: Apply Tenant Features Filter
Service --> Gateway: Equipment List (Filtered)
deactivate Service

Gateway --> React: 200 OK {equipment: [...]}
deactivate Gateway

React -> React: Update State
React --> User: Display Equipment
deactivate React

@enduml
```

---

## 🧩 COMPONENT DIAGRAM

### Microservices Architecture

```plantuml
@startuml Microservices_Architecture

!define ICONURL https://raw.githubusercontent.com/tupadr3/plantuml-icon-font-sprites/v2.4.0

skinparam componentStyle rectangle

' External Systems
component [React Web App] as WebApp
component [Mobile App] as MobileApp
cloud "External ERP\n(SAP/Odoo)" as ERP

' API Gateway
package "API Gateway (YARP)" {
  component [Gateway] as Gateway
  component [Auth Middleware] as GatewayAuth
  component [Rate Limiting] as RateLimit
  component [Load Balancer] as LB
}

' Microservices
package "Core Services" {
  component [Identity Service] as Identity
  component [Equipment Service] as Equipment
  component [WorkOrder Service] as WorkOrder
  component [Inventory Service] as Inventory
  component [Planning Service] as Planning
}

package "Advanced Services" {
  component [Analytics Service] as Analytics
  component [AI Service (Python)] as AI
  component [Notification Service] as Notification
  component [Document Service] as Document
}

package "Platform Services" {
  component [Tenant Service] as Tenant
  component [Billing Service] as Billing
  component [Integration Service] as Integration
  component [Audit Service] as Audit
}

' Message Broker
queue "RabbitMQ" as MQ {
  queue [WorkOrder Events] as WO_Events
  queue [Equipment Events] as Equip_Events
  queue [Stock Events] as Stock_Events
  queue [Notification Events] as Notif_Events
}

' Databases
database "SQL Server" {
  database [Identity DB] as IdentityDB
  database [Equipment DB] as EquipmentDB
  database [WorkOrder DB] as WorkOrderDB
  database [Inventory DB] as InventoryDB
}

database "MongoDB" {
  database [Document DB] as DocDB
  database [Audit DB] as AuditDB
}

database "PostgreSQL" {
  database [Time Series DB] as TimeSeriesDB
  database [Analytics DB] as AnalyticsDB
}

database "Redis Cache" as Redis
database "ElasticSearch" as ES

' Storage
storage "Blob Storage" as Blob

' Monitoring
component [Prometheus] as Prometheus
component [Grafana] as Grafana
component [ELK Stack] as ELK

' Relationships
WebApp --> Gateway
MobileApp --> Gateway

Gateway --> GatewayAuth
Gateway --> RateLimit
Gateway --> LB

LB --> Identity
LB --> Equipment
LB --> WorkOrder
LB --> Inventory
LB --> Planning
LB --> Analytics
LB --> AI
LB --> Notification
LB --> Document
LB --> Tenant
LB --> Billing
LB --> Integration
LB --> Audit

Identity --> IdentityDB
Identity --> Redis

Equipment --> EquipmentDB
Equipment --> MQ
Equipment --> ES

WorkOrder --> WorkOrderDB
WorkOrder --> MQ

Inventory --> InventoryDB
Inventory --> MQ

Planning --> TimeSeriesDB
Planning --> MQ

Analytics --> AnalyticsDB
Analytics --> Redis

AI --> TimeSeriesDB
AI --> MQ

Notification --> MQ
Notification --> Redis

Document --> DocDB
Document --> Blob

Tenant --> IdentityDB

Billing --> IdentityDB

Integration --> ERP
Integration --> MQ

Audit --> AuditDB

' Monitoring
Identity ..> Prometheus
Equipment ..> Prometheus
WorkOrder ..> Prometheus
Prometheus --> Grafana

Identity ..> ELK
Equipment ..> ELK
WorkOrder ..> ELK

@enduml
```

---

## 🚀 DEPLOYMENT DIAGRAM

### Kubernetes Deployment Architecture

```plantuml
@startuml Kubernetes_Deployment

!define KubernetesPuml https://raw.githubusercontent.com/dcasati/kubernetes-PlantUML/master/dist

cloud "Azure Cloud / On-Premise" {
  
  node "Kubernetes Cluster" {
    
    package "Ingress Layer" {
      component [NGINX Ingress Controller] as Ingress
      component [SSL/TLS Termination] as SSL
    }
    
    package "Gateway Namespace" {
      node "API Gateway Pods" {
        component [Gateway Pod 1] as GW1
        component [Gateway Pod 2] as GW2
        component [Gateway Pod 3] as GW3
      }
      component [Gateway Service] as GWSvc
    }
    
    package "Services Namespace" {
      node "Identity Service Pods" {
        component [Identity Pod 1] as ID1
        component [Identity Pod 2] as ID2
      }
      
      node "Equipment Service Pods" {
        component [Equipment Pod 1] as EQ1
        component [Equipment Pod 2] as EQ2
        component [Equipment Pod 3] as EQ3
      }
      
      node "WorkOrder Service Pods" {
        component [WorkOrder Pod 1] as WO1
        component [WorkOrder Pod 2] as WO2
      }
      
      node "AI Service Pods" {
        component [AI Pod 1] as AI1
        component [AI Pod 2] as AI2
      }
    }
    
    package "Data Namespace" {
      node "SQL Server StatefulSet" {
        component [SQL Primary] as SQL1
        component [SQL Replica] as SQL2
      }
      
      node "MongoDB StatefulSet" {
        component [Mongo Primary] as Mongo1
        component [Mongo Secondary] as Mongo2
      }
      
      node "Redis Cluster" {
        component [Redis Master] as Redis1
        component [Redis Slave] as Redis2
      }
      
      node "RabbitMQ Cluster" {
        component [RabbitMQ Node 1] as RMQ1
        component [RabbitMQ Node 2] as RMQ2
      }
    }
    
    package "Monitoring Namespace" {
      component [Prometheus] as Prom
      component [Grafana] as Graf
      component [Elasticsearch] as ES
      component [Kibana] as Kibana
    }
    
    package "Storage" {
      storage [Persistent Volume (Azure Disk)] as PV1
      storage [Persistent Volume (Azure Disk)] as PV2
      storage [Azure Blob Storage] as Blob
    }
  }
}

' External Users
actor "Users" as Users
cloud "Internet" as Internet

' Relationships
Users --> Internet
Internet --> SSL
SSL --> Ingress
Ingress --> GWSvc

GWSvc --> GW1
GWSvc --> GW2
GWSvc --> GW3

GW1 --> ID1
GW1 --> EQ1
GW1 --> WO1
GW1 --> AI1

ID1 --> SQL1
EQ1 --> SQL1
WO1 --> SQL1

EQ1 --> RMQ1
WO1 --> RMQ1

AI1 --> Mongo1

SQL1 --> PV1
Mongo1 --> PV2

ID1 --> Redis1
EQ1 --> Redis1

EQ1 ..> Prom
WO1 ..> Prom
Prom --> Graf

EQ1 ..> ES
ES --> Kibana

@enduml
```

### Docker Compose Local Development

```plantuml
@startuml Docker_Compose_Local

node "Developer Machine" {
  
  component [Docker Desktop] as Docker
  
  package "GMAO Containers" {
    
    component [API Gateway\n:5000] as Gateway
    
    component [Identity Service\n:5001] as Identity
    
    component [Equipment Service\n:5002] as Equipment
    
    component [WorkOrder Service\n:5003] as WorkOrder
    
    component [AI Service\n:8000] as AI
    
    component [React App\n:3000] as React
  }
  
  package "Infrastructure Containers" {
    
    database [SQL Server\n:1433] as SQL
    
    database [MongoDB\n:27017] as Mongo
    
    database [Redis\n:6379] as Redis
    
    queue [RabbitMQ\n:5672\n:15672 (UI)] as RabbitMQ
    
    database [PostgreSQL\n:5432] as Postgres
    
    database [ElasticSearch\n:9200] as ES
    
    component [Kibana\n:5601] as Kibana
    
    component [Prometheus\n:9090] as Prom
    
    component [Grafana\n:3001] as Graf
  }
  
  package "Networks" {
    cloud [gmao-network] as Network
  }
  
  storage "Volumes" {
    folder [sql-data]
    folder [mongo-data]
    folder [redis-data]
    folder [rabbitmq-data]
    folder [es-data]
  }
}

actor Developer

Developer --> React

React --> Gateway
Gateway --> Identity
Gateway --> Equipment
Gateway --> WorkOrder
Gateway --> AI

Identity --> SQL
Equipment --> SQL
WorkOrder --> SQL
AI --> Postgres

Equipment --> RabbitMQ
WorkOrder --> RabbitMQ

Equipment --> Redis
Identity --> Redis

Equipment --> ES

SQL --> [sql-data]
Mongo --> [mongo-data]
Redis --> [redis-data]
RabbitMQ --> [rabbitmq-data]
ES --> [es-data]

Gateway -[hidden]- Network
Identity -[hidden]- Network
Equipment -[hidden]- Network

@enduml
```

---

## 📊 ACTIVITY DIAGRAMS

### Predictive Maintenance Workflow

```plantuml
@startuml Predictive_Maintenance_Activity

start

:Scheduler triggers daily prediction job;

:AI Service fetches sensor data\nfor all equipment (last 30 days);

partition "For Each Equipment" {
  
  :Load equipment metadata;
  
  :Preprocess sensor data;
  
  :Extract features;
  
  :Load trained LSTM model;
  
  :Run prediction;
  
  :Calculate failure probability;
  
  if (Probability > 80%?) then (yes)
    :Mark as HIGH RISK;
    
    :Calculate RUL\n(Remaining Useful Life);
    
    :Generate recommendation;
    
    :Create prediction record;
    
    fork
      :Send alert to Manager;
    fork again
      :Create preventive\nmaintenance work order;
    fork again
      :Update equipment criticality score;
    end fork
    
  else (no)
    if (Probability > 50%?) then (yes)
      :Mark as MEDIUM RISK;
      :Schedule inspection;
    else (no)
      :Mark as LOW RISK;
      :Continue monitoring;
    endif
  endif
  
  :Save prediction to database;
}

:Update Analytics Dashboard;

:Generate prediction report;

stop

@enduml
```

### Work Order Execution Process

```plantuml
@startuml WorkOrder_Execution_Activity

|Manager|
start
:Create Work Order;
:Set Priority & Details;

|System|
:Validate Work Order;
:Publish WorkOrderCreated event;

|Planning Service|
:Receive event;
:Find available technicians;
:Check skills & workload;
:Auto-assign best technician;

|Notification Service|
:Send assignment notification;

|Technician|
:Receive notification;
:View work order details;
:Accept work order;

|System|
:Update status to ASSIGNED;

|Technician|
:Travel to location;
:Start work order;

|System|
:Update status to IN_PROGRESS;
:Start time tracking;

|Technician|
while (Work completed?) is (no)
  :Perform task;
  :Check checklist item;
  
  if (Need spare part?) then (yes)
    :Request spare part;
    
    |Inventory Service|
    :Reserve spare part;
    :