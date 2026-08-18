# GMAO 2.0 - Complete Testing Guide

> **Manual walkthrough, not an automated test suite.** These are curl/Postman
> steps for exercising the running services by hand. Automated tests live in
> `tests/` and run in CI.

Comprehensive step-by-step guide for testing all microservices in the GMAO (Gestion de Maintenance Assistée par Ordinateur) 2.0 system.

---

## Table of Contents
1. [Prerequisites](#1-prerequisites)
2. [Starting Services](#2-starting-services-step-by-step)
3. [Service Health Check](#3-service-health-check)
4. [Authentication Setup](#4-authentication-setup)
5. [Test Scenario 1: Equipment Management](#5-test-scenario-1-equipment-management)
6. [Test Scenario 2: Work Order Workflow](#6-test-scenario-2-work-order-workflow)
7. [Test Scenario 3: Inventory Management](#7-test-scenario-3-inventory-management)
8. [Test Scenario 4: API Gateway Routing](#8-test-scenario-4-api-gateway-routing)
9. [Event-Driven Architecture Verification](#9-event-driven-architecture-verification)
10. [Database Verification](#10-database-verification)
11. [Sample Curl Commands](#11-sample-curl-commands-windows)
12. [Troubleshooting](#12-troubleshooting)
13. [Success Criteria](#13-success-criteria)

---

## 1. Prerequisites

### Required Software Running

**Check Docker Desktop Status:**
```cmd
docker ps
```

**Expected containers:**
- SQL Server (port 1433)
- MongoDB (port 27017)
- RabbitMQ (ports 5672, 15672)
- Redis (port 6379)

**Start Docker containers if not running:**
```cmd
cd D:\GMAO2.0
docker-compose up -d
```

### Port Availability Check

**Windows PowerShell:**
```powershell
# Check if ports are available
Test-NetConnection -ComputerName localhost -Port 5164
Test-NetConnection -ComputerName localhost -Port 5279
Test-NetConnection -ComputerName localhost -Port 5280
Test-NetConnection -ComputerName localhost -Port 5281
Test-NetConnection -ComputerName localhost -Port 5282
Test-NetConnection -ComputerName localhost -Port 5000
```

**Windows CMD:**
```cmd
netstat -ano | findstr :5164
netstat -ano | findstr :5279
netstat -ano | findstr :5280
netstat -ano | findstr :5281
netstat -ano | findstr :5282
netstat -ano | findstr :5000
```

If any port is in use, kill the process:
```cmd
taskkill /PID <process_id> /F
```

### Verify All Services Compiled

```cmd
cd D:\GMAO2.0
dotnet build --configuration Release
```

Expected output: `Build succeeded` with 0 errors.

---

## 2. Starting Services (Step-by-Step)

**IMPORTANT:** Open 6 separate Command Prompt or PowerShell windows. Start services in order and wait 5 seconds between each.

### Terminal 1: Identity Service

```cmd
cd D:\GMAO2.0\src\Services\Identity\Identity.API
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [IdentityService] IdentityService starting up
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5164
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7164
```

✅ **Identity Service is ready**

---

### Terminal 2: Equipment Service

```cmd
cd D:\GMAO2.0\src\Services\Equipment\Equipment.API
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [EquipmentService] EquipmentService starting up
[HH:mm:ss INF] RabbitMQ MessagePublisher initialized for exchange gmao_events
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5279
```

✅ **Equipment Service is ready**

---

### Terminal 3: WorkOrder Service
  
```cmd
cd D:\GMAO2.0\src\Services\WorkOrder\WorkOrder.API
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [WorkOrderService] WorkOrderService starting up
[HH:mm:ss INF] RabbitMQ MessagePublisher initialized for exchange gmao_events
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5280
```

✅ **WorkOrder Service is ready**

---

### Terminal 4: Notification Service

```cmd
cd D:\GMAO2.0\src\Services\Notification\Notification.API
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [NotificationService] NotificationService starting up
[HH:mm:ss INF] RabbitMQ Consumer started for exchange: gmao_events
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5281
```

✅ **Notification Service is ready and listening for events**

---

### Terminal 5: Inventory Service

```cmd
cd D:\GMAO2.0\src\Services\Inventory\Inventory.API
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [InventoryService] InventoryService starting up
[HH:mm:ss INF] RabbitMQ MessagePublisher initialized for exchange gmao_events
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5282
```

✅ **Inventory Service is ready**

---

### Terminal 6: API Gateway

```cmd
cd D:\GMAO2.0\src\ApiGateway
dotnet run
```

**Wait for this output:**
```
[HH:mm:ss INF] [ApiGateway] ApiGateway starting up
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

✅ **API Gateway is ready**

---

## 3. Service Health Check

Open your browser and verify each service is running:

| Service | Swagger UI | Health Check | Expected Status |
|---------|-----------|--------------|-----------------|
| **Identity** | http://localhost:5164/swagger | http://localhost:5164/health | ✅ Healthy |
| **Equipment** | http://localhost:5279/swagger | http://localhost:5279/health | ✅ Healthy |
| **WorkOrder** | http://localhost:5280/swagger | http://localhost:5280/health | ✅ Healthy |
| **Notification** | http://localhost:5281/swagger | http://localhost:5281/health | ✅ Healthy |
| **Inventory** | http://localhost:5282/swagger | http://localhost:5282/health | ✅ Healthy |
| **Gateway** | N/A | http://localhost:5000/health | ✅ Healthy |

### Gateway Health Check Response

```json
{
  "status": "healthy",
  "service": "API Gateway",
  "timestamp": "2024-02-19T15:30:00Z",
  "version": "2.0",
  "routes": [
    "/identity/* → Identity Service (port 5164)",
    "/equipment/* → Equipment Service (port 5279)",
    "/workorder/* → WorkOrder Service (port 5280)",
    "/notifications/* → Notification Service (port 5281)",
    "/inventory/* → Inventory Service (port 5282)"
  ],
  "services": {
    "identity": "http://localhost:5164",
    "equipment": "http://localhost:5279",
    "workOrder": "http://localhost:5280",
    "notifications": "http://localhost:5281",
    "inventory": "http://localhost:5282"
  }
}
```

---

## 4. Authentication Setup

### Step 1: Register a New User (Optional - if no user exists)

**Open Identity Swagger:** http://localhost:5164/swagger

**Navigate to:** `POST /api/Auth/register`

**Click "Try it out"** and use this sample data:

```json
{
  "email": "testuser@gmao.com",
  "password": "Test@12345",
  "firstName": "John",
  "lastName": "Doe",
  "companyName": "ACME Manufacturing",
  "phoneNumber": "+1234567890"
}
```

**Click "Execute"**

**Expected Response (201 Created):**
```json
{
  "id": "12345678-1234-1234-1234-123456789abc",
  "email": "testuser@gmao.com",
  "firstName": "John",
  "lastName": "Doe",
  "tenantId": "tenant-12345678-1234-1234-1234-123456789abc"
}
```

---

### Step 2: Login to Get JWT Token

**Navigate to:** `POST /api/Auth/login`

**Click "Try it out"** and enter:

```json
{
  "email": "testuser@gmao.com",
  "password": "Test@12345"
}
```

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjEyMzQ1Njc4LTEyMzQtMTIzNC0xMjM0LTEyMzQ1Njc4OWFiYyIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6InRlc3R1c2VyQGdtYW8uY29tIiwiVGVuYW50SWQiOiJ0ZW5hbnQtMTIzNDU2NzgtMTIzNC0xMjM0LTEyMzQtMTIzNDU2Nzg5YWJjIn0...",
  "email": "testuser@gmao.com",
  "firstName": "John",
  "lastName": "Doe",
  "tenantId": "tenant-12345678-1234-1234-1234-123456789abc",
  "roles": ["User"]
}
```

---

### Step 3: Authorize in Each Service Swagger

**For each service (Equipment, WorkOrder, Notification, Inventory):**

1. Open the service's Swagger UI
2. Click the **"Authorize"** button (lock icon) at the top right
3. In the "Value" field, paste the **entire token** (do NOT add "Bearer " prefix - Swagger adds it automatically)
4. Click **"Authorize"**
5. Click **"Close"**

You should see the lock icon change to 🔓 (unlocked).

**Services to authorize:**
- ✅ Equipment: http://localhost:5279/swagger
- ✅ WorkOrder: http://localhost:5280/swagger
- ✅ Notification: http://localhost:5281/swagger
- ✅ Inventory: http://localhost:5282/swagger

---

## 5. Test Scenario 1: Equipment Management

**Open Equipment Swagger:** http://localhost:5279/swagger

**Make sure you've authorized with your JWT token first!**

---

### 5.1 Get All Equipment (Initial Check)

**Navigate to:** `GET /api/Equipment`

**Click "Try it out"** → **"Execute"**

**Expected Response (200 OK):**
```json
{
  "totalCount": 0,
  "equipment": []
}
```

*(Empty list if this is first time running)*

---

### 5.2 Create New Equipment

**Navigate to:** `POST /api/Equipment`

**Click "Try it out"** and use this sample data:

```json
{
  "name": "CNC Machine #1",
  "serialNumber": "CNC-2024-001",
  "manufacturer": "Haas Automation",
  "model": "VF-2SS",
  "type": "Milling Machine",
  "installationDate": "2024-01-15T00:00:00Z",
  "location": "Production Floor A - Bay 3",
  "notes": "Vertical machining center with 4th axis capability"
}
```

**Click "Execute"**

**Expected Response (201 Created):**
```json
{
  "id": "eq-12345678-1234-1234-1234-123456789abc",
  "name": "CNC Machine #1",
  "serialNumber": "CNC-2024-001",
  "manufacturer": "Haas Automation",
  "model": "VF-2SS",
  "type": "Milling Machine",
  "status": "Operational",
  "installationDate": "2024-01-15T00:00:00Z",
  "location": "Production Floor A - Bay 3",
  "notes": "Vertical machining center with 4th axis capability",
  "createdAt": "2024-02-19T15:35:00Z",
  "tenantId": "tenant-12345678-1234-1234-1234-123456789abc"
}
```

**💡 Save the `id` value - you'll need it for creating work orders!**

---

### 5.3 Check Notification Console

**Go to Terminal 4 (Notification Service)** and look for this output:

```
[HH:mm:ss INF] Received RabbitMQ event: equipment.created
[HH:mm:ss INF] Created notification for event: Equipment Created
[HH:mm:ss INF] Notification saved: Equipment 'CNC Machine #1' has been created
```

✅ **Event-driven communication is working!**

---

### 5.4 Get Equipment Statistics

**Navigate to:** `GET /api/Equipment/stats`

**Click "Try it out"** → **"Execute"**

**Expected Response (200 OK):**
```json
{
  "totalEquipment": 1,
  "operationalCount": 1,
  "maintenanceCount": 0,
  "downCount": 0,
  "retiredCount": 0
}
```

---

### 5.5 Create More Equipment (Optional)

Create additional equipment to test filtering:

**Sample 2 - Hydraulic Press:**
```json
{
  "name": "Hydraulic Press #5",
  "serialNumber": "HP-2023-005",
  "manufacturer": "Greenerd Press",
  "model": "H-150-12-12",
  "type": "Press",
  "installationDate": "2023-06-20T00:00:00Z",
  "location": "Production Floor B - Bay 7"
}
```

**Sample 3 - Air Compressor:**
```json
{
  "name": "Air Compressor System",
  "serialNumber": "AC-2022-001",
  "manufacturer": "Atlas Copco",
  "model": "GA 75 VSD+",
  "type": "Compressor",
  "installationDate": "2022-03-10T00:00:00Z",
  "location": "Utility Room 2"
}
```

---

## 6. Test Scenario 2: Work Order Workflow

**Open WorkOrder Swagger:** http://localhost:5280/swagger

**Make sure you've authorized with your JWT token!**

---

### 6.1 Create a Work Order

**Navigate to:** `POST /api/WorkOrder`

**Click "Try it out"** and use the Equipment ID from Section 5.2:

```json
{
  "title": "Quarterly Preventive Maintenance - CNC Machine #1",
  "description": "Perform quarterly PM including: lubrication of all moving parts, inspection of spindle bearings, check coolant levels, verify tool calibration, clean filters, inspect electrical connections.",
  "equipmentId": "eq-12345678-1234-1234-1234-123456789abc",
  "priority": "Medium",
  "type": "Preventive",
  "scheduledStartDate": "2024-02-25T08:00:00Z",
  "estimatedDuration": 120
}
```

**Click "Execute"**

**Expected Response (201 Created):**
```json
{
  "id": "wo-12345678-1234-1234-1234-123456789abc",
  "workOrderNumber": "WO-2024-001",
  "title": "Quarterly Preventive Maintenance - CNC Machine #1",
  "description": "Perform quarterly PM including...",
  "equipmentId": "eq-12345678-1234-1234-1234-123456789abc",
  "equipment": {
    "id": "eq-12345678-1234-1234-1234-123456789abc",
    "name": "CNC Machine #1",
    "serialNumber": "CNC-2024-001"
  },
  "status": "Open",
  "priority": "Medium",
  "type": "Preventive",
  "scheduledStartDate": "2024-02-25T08:00:00Z",
  "estimatedDuration": 120,
  "createdAt": "2024-02-19T15:40:00Z"
}
```

**💡 Save the `id` value for the next steps!**

---

### 6.2 Check Notification Console

**Terminal 4 should show:**
```
[HH:mm:ss INF] Received RabbitMQ event: workorder.created
[HH:mm:ss INF] Created notification: Work Order 'WO-2024-001' has been created
```

---

### 6.3 Assign Work Order to Technician

**Navigate to:** `POST /api/WorkOrder/{id}/assign`

**Enter the Work Order ID** in the `id` parameter

**Request body:**
```json
{
  "assignedTo": "tech-john-smith",
  "notes": "Assigned to John Smith - Senior Maintenance Technician"
}
```

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "id": "wo-12345678-1234-1234-1234-123456789abc",
  "workOrderNumber": "WO-2024-001",
  "status": "Assigned",
  "assignedTo": "tech-john-smith",
  "assignedAt": "2024-02-19T15:42:00Z"
}
```

**Terminal 4 should show:**
```
[HH:mm:ss INF] Received RabbitMQ event: workorder.assigned
```

---

### 6.4 Start Work Order

**Navigate to:** `POST /api/WorkOrder/{id}/start`

**Enter the Work Order ID**

**Request body:**
```json
{
  "notes": "Starting preventive maintenance. All tools and parts prepared."
}
```

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "id": "wo-12345678-1234-1234-1234-123456789abc",
  "status": "InProgress",
  "actualStartDate": "2024-02-19T15:45:00Z"
}
```

---

### 6.5 Complete Work Order

**Navigate to:** `POST /api/WorkOrder/{id}/complete`

**Enter the Work Order ID**

**Request body:**
```json
{
  "completionNotes": "All preventive maintenance tasks completed successfully. Spindle bearings in good condition. Replaced air filter and hydraulic fluid. Machine tested and operational.",
  "actualDuration": 115
}
```

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "id": "wo-12345678-1234-1234-1234-123456789abc",
  "status": "Completed",
  "actualEndDate": "2024-02-19T16:40:00Z",
  "actualDuration": 115,
  "completionNotes": "All preventive maintenance tasks completed successfully..."
}
```

**Terminal 4 should show:**
```
[HH:mm:ss INF] Received RabbitMQ event: workorder.completed
[HH:mm:ss INF] Created notification: Work Order 'WO-2024-001' has been completed
```

---

### 6.6 Get Work Order Statistics

**Navigate to:** `GET /api/WorkOrder/stats`

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "totalWorkOrders": 1,
  "openCount": 0,
  "assignedCount": 0,
  "inProgressCount": 0,
  "completedCount": 1,
  "cancelledCount": 0,
  "avgCompletionTime": 115.0
}
```

---

## 7. Test Scenario 3: Inventory Management

**Open Inventory Swagger:** http://localhost:5282/swagger

**Make sure you've authorized with your JWT token!**

---

### 7.1 Create a Supplier

**Navigate to:** `POST /api/Supplier`

**Click "Try it out"** and use this data:

```json
{
  "companyName": "Industrial Parts Supply Co.",
  "contactPerson": "Sarah Johnson",
  "email": "sarah.johnson@ipsco.com",
  "phone": "+1-555-0123",
  "address": "1234 Industrial Park Dr, Manufacturing City, MC 12345",
  "rating": 5
}
```

**Click "Execute"**

**Expected Response (201 Created):**
```json
{
  "id": "sup-12345678-1234-1234-1234-123456789abc",
  "companyName": "Industrial Parts Supply Co.",
  "contactPerson": "Sarah Johnson",
  "email": "sarah.johnson@ipsco.com",
  "phone": "+1-555-0123",
  "address": "1234 Industrial Park Dr, Manufacturing City, MC 12345",
  "rating": 5,
  "createdAt": "2024-02-19T16:50:00Z"
}
```

**💡 Save the supplier `id` for the next step!**

---

### 7.2 Create Spare Parts

**Navigate to:** `POST /api/SparePart`

**Part 1 - Bearing (Normal Stock):**
```json
{
  "partNumber": "BRG-6205-2RS",
  "name": "Deep Groove Ball Bearing 6205-2RS",
  "description": "Sealed ball bearing, 25x52x15mm, suitable for motors and pumps",
  "category": "Bearings",
  "manufacturer": "SKF",
  "unitPrice": 12.50,
  "quantityInStock": 50,
  "minimumStockLevel": 10,
  "reorderLevel": 20,
  "location": "Warehouse A - Shelf 3B",
  "supplierId": "sup-12345678-1234-1234-1234-123456789abc"
}
```

**Expected Response:** Spare part created with ID.

**Part 2 - Belt (LOW Stock - will trigger alert):**
```json
{
  "partNumber": "BELT-V-A43",
  "name": "V-Belt Type A43",
  "description": "Industrial V-belt, 43 inch length, Type A profile",
  "category": "Belts",
  "manufacturer": "Gates",
  "unitPrice": 18.90,
  "quantityInStock": 7,
  "minimumStockLevel": 10,
  "reorderLevel": 15,
  "location": "Warehouse B - Shelf 2A"
}
```

**Expected Response:** Spare part created.

**💡 This part is ALREADY below minimum stock level!**

**Part 3 - Oil Filter:**
```json
{
  "partNumber": "OIL-FILTER-HF6053",
  "name": "Hydraulic Oil Filter HF6053",
  "description": "High-efficiency hydraulic oil filter, 10 micron",
  "category": "Filters",
  "manufacturer": "Parker",
  "unitPrice": 28.75,
  "quantityInStock": 25,
  "minimumStockLevel": 5,
  "reorderLevel": 10,
  "location": "Warehouse A - Shelf 5C",
  "supplierId": "sup-12345678-1234-1234-1234-123456789abc"
}
```

**💡 Save one spare part `id` for stock adjustment!**

---

### 7.3 Get Low Stock Parts

**Navigate to:** `GET /api/SparePart/low-stock`

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "totalCount": 1,
  "spareParts": [
    {
      "id": "...",
      "partNumber": "BELT-V-A43",
      "name": "V-Belt Type A43",
      "quantityInStock": 7,
      "minimumStockLevel": 10,
      "supplier": null
    }
  ]
}
```

---

### 7.4 Get Inventory Statistics

**Navigate to:** `GET /api/SparePart/stats`

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "totalParts": 3,
  "lowStockParts": 1,
  "outOfStockParts": 0,
  "totalInventoryValue": 1468.75,
  "totalMovementsToday": 0
}
```

---

### 7.5 Adjust Stock - Stock OUT

**Navigate to:** `POST /api/SparePart/{id}/adjust-stock`

**Use the Oil Filter ID** from step 7.2

**Request body (Issue 10 filters for work order):**
```json
{
  "adjustmentQuantity": -10,
  "movementType": "StockOut",
  "referenceType": "WorkOrder",
  "referenceId": "wo-12345678-1234-1234-1234-123456789abc",
  "notes": "Parts issued for WO-2024-001 - CNC Machine PM"
}
```

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "message": "Stock adjusted successfully",
  "sparePart": {
    "id": "...",
    "partNumber": "OIL-FILTER-HF6053",
    "quantityInStock": 15,
    "updatedAt": "2024-02-19T17:00:00Z"
  },
  "movement": {
    "id": "mov-12345678-1234-1234-1234-123456789abc",
    "sparePartId": "...",
    "movementType": "StockOut",
    "quantity": 10,
    "unitPrice": 28.75,
    "referenceType": "WorkOrder",
    "referenceId": "wo-12345678-1234-1234-1234-123456789abc",
    "notes": "Parts issued for WO-2024-001 - CNC Machine PM"
  }
}
```

**Terminal 4 should show:**
```
[HH:mm:ss INF] Received RabbitMQ event: sparepart.stockadjusted
```

---

### 7.6 Adjust Stock - Trigger Low Stock Alert

**Navigate to:** `POST /api/SparePart/{id}/adjust-stock`

**Use the Bearing ID** from step 7.2

**Request body (Issue enough to cross threshold):**
```json
{
  "adjustmentQuantity": -42,
  "movementType": "StockOut",
  "referenceType": "WorkOrder",
  "notes": "Major maintenance project - multiple machines"
}
```

**Click "Execute"**

**Expected Response:** Stock adjusted, new quantity = 8 (below minimum of 10)

**Terminal 4 should show LOW STOCK ALERT:**
```
[HH:mm:ss INF] Received RabbitMQ event: sparepart.stockadjusted
[HH:mm:ss INF] Received RabbitMQ event: inventory.lowstock
[HH:mm:ss WRN] Low stock alert for part BRG-6205-2RS: 8 < 10
[HH:mm:ss INF] Created notification: Low Stock Alert - Part 'BRG-6205-2RS' is below minimum level
```

✅ **Low stock alert system is working!**

---

### 7.7 Adjust Stock - Stock IN (Receiving)

**Navigate to:** `POST /api/SparePart/{id}/adjust-stock`

**Use the same Bearing ID**

**Request body (Receive new shipment):**
```json
{
  "adjustmentQuantity": 50,
  "movementType": "StockIn",
  "referenceType": "Purchase",
  "notes": "Received shipment from Industrial Parts Supply Co. - PO#2024-0156"
}
```

**Click "Execute"**

**Expected Response:** Stock adjusted, new quantity = 58

---

### 7.8 View Inventory Movements

**Navigate to:** `GET /api/InventoryMovement`

**Click "Execute"**

**Expected Response (200 OK):**
```json
{
  "totalCount": 3,
  "movements": [
    {
      "id": "...",
      "sparePartId": "...",
      "sparePart": {
        "partNumber": "BRG-6205-2RS",
        "name": "Deep Groove Ball Bearing 6205-2RS"
      },
      "movementType": "StockIn",
      "quantity": 50,
      "unitPrice": 12.50,
      "referenceType": "Purchase",
      "notes": "Received shipment...",
      "createdAt": "2024-02-19T17:05:00Z"
    },
    // ... more movements
  ]
}
```

---

### 7.9 Filter Movements by Part

**Navigate to:** `GET /api/InventoryMovement`

**Add query parameter:** `sparePartId={bearing_id}`

**Click "Execute"**

**Expected Response:** Only movements for that specific part.

---

## 8. Test Scenario 4: API Gateway Routing

Test accessing services through the API Gateway instead of directly.

### 8.1 Test Gateway Authentication

**Using curl or Postman:**

```bash
curl -X POST http://localhost:5000/identity/api/Auth/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"testuser@gmao.com\",\"password\":\"Test@12345\"}"
```

**Expected:** JWT token returned via gateway.

---

### 8.2 Test Gateway Equipment Route

```bash
curl -X GET http://localhost:5000/equipment/api/Equipment ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

**Expected:** Equipment list returned via gateway.

---

### 8.3 Test Gateway Work Order Route

```bash
curl -X GET http://localhost:5000/workorder/api/WorkOrder ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

**Expected:** Work order list returned via gateway.

---

### 8.4 Test Gateway Inventory Route

```bash
curl -X GET http://localhost:5000/inventory/api/SparePart ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

**Expected:** Spare parts list returned via gateway.

---

### 8.5 Verify CORS Headers

**Open browser developer tools (F12) → Network tab**

Make a request from Swagger UI and check response headers:

Expected headers:
```
access-control-allow-origin: *
access-control-allow-methods: GET, POST, PUT, DELETE, OPTIONS
access-control-allow-headers: *
```

---

## 9. Event-Driven Architecture Verification

### 9.1 RabbitMQ Management UI

**Open browser:** http://localhost:15672

**Login credentials:**
- Username: `guest`
- Password: `guest`

---

### 9.2 View Exchange

1. Click **"Exchanges"** tab
2. Find **"gmao_events"** exchange
3. Click on it
4. You should see:
   - Type: `topic`
   - Durable: `Yes`
   - Auto delete: `No`

---

### 9.3 View Bindings

Scroll down to **"Bindings"** section.

You should see bindings to various queues for routing keys like:
- `equipment.created`
- `workorder.created`
- `workorder.assigned`
- `workorder.completed`
- `sparepart.created`
- `sparepart.stockadjusted`
- `inventory.lowstock`
- `supplier.created`

---

### 9.4 Message Rates

Click on **"Overview"** tab → Check message rates

If you completed the test scenarios, you should see:
- Message rate: Several messages published
- Delivery rate: Messages delivered to Notification Service

---

### 9.5 Notification Service Console Verification

**Go to Terminal 4** and review the log:

You should see entries like:
```
[HH:mm:ss INF] Received RabbitMQ event: equipment.created
[HH:mm:ss INF] Received RabbitMQ event: workorder.created
[HH:mm:ss INF] Received RabbitMQ event: workorder.assigned
[HH:mm:ss INF] Received RabbitMQ event: workorder.completed
[HH:mm:ss INF] Received RabbitMQ event: sparepart.created
[HH:mm:ss INF] Received RabbitMQ event: sparepart.stockadjusted
[HH:mm:ss INF] Received RabbitMQ event: inventory.lowstock
[HH:mm:ss WRN] Low stock alert for part BRG-6205-2RS: 8 < 10
```

✅ **All events are being published and consumed correctly!**

---

## 10. Database Verification

### 10.1 SQL Server Databases

**Open SQL Server Management Studio (SSMS)**

**Connect to:**
- Server: `localhost,1433`
- Authentication: SQL Server Authentication
- Login: `sa`
- Password: Your SQL Server password

**Verify databases exist:**
1. ✅ `GMAO_Identity`
2. ✅ `GMAO_Equipment`
3. ✅ `GMAO_WorkOrder`
4. ✅ `GMAO_Inventory`

---

### 10.2 Check Identity Data

**Expand:** `GMAO_Identity` → `Tables`

**Run query:**
```sql
USE GMAO_Identity;

-- Check users
SELECT Id, Email, FirstName, LastName, TenantId, CreatedAt
FROM Users
WHERE Email = 'testuser@gmao.com';
```

**Expected:** Your test user with TenantId.

---

### 10.3 Check Equipment Data

**Run query:**
```sql
USE GMAO_Equipment;

-- Check equipment
SELECT Id, Name, SerialNumber, Manufacturer, Model, Status, CreatedAt
FROM Equipment
WHERE IsDeleted = 0
ORDER BY CreatedAt DESC;
```

**Expected:** CNC Machine #1 and other equipment you created.

---

### 10.4 Check Work Order Data

**Run query:**
```sql
USE GMAO_WorkOrder;

-- Check work orders
SELECT Id, WorkOrderNumber, Title, Status, Priority, Type, CreatedAt, CompletedAt
FROM WorkOrders
WHERE IsDeleted = 0
ORDER BY CreatedAt DESC;
```

**Expected:** Your completed work order with status "Completed".

---

### 10.5 Check Inventory Data

**Run query:**
```sql
USE GMAO_Inventory;

-- Check spare parts
SELECT Id, PartNumber, Name, QuantityInStock, MinimumStockLevel, UnitPrice, CreatedAt
FROM SpareParts
WHERE IsDeleted = 0
ORDER BY CreatedAt DESC;

-- Check inventory movements
SELECT
    im.Id,
    sp.PartNumber,
    im.MovementType,
    im.Quantity,
    im.ReferenceType,
    im.Notes,
    im.CreatedAt
FROM InventoryMovements im
JOIN SpareParts sp ON im.SparePartId = sp.Id
ORDER BY im.CreatedAt DESC;

-- Check suppliers
SELECT Id, CompanyName, ContactPerson, Email, Rating, CreatedAt
FROM Suppliers
WHERE IsDeleted = 0;
```

**Expected:** All spare parts, movements, and suppliers you created.

---

### 10.6 MongoDB - Notifications

**Open MongoDB Compass**

**Connect to:** `mongodb://localhost:27017`

**Select database:** `GMAO_Notifications`

**Select collection:** `notifications`

**You should see documents like:**
```json
{
  "_id": ObjectId("..."),
  "Id": "not-12345678-1234-1234-1234-123456789abc",
  "UserId": null,
  "TenantId": "tenant-12345678-1234-1234-1234-123456789abc",
  "Type": "EquipmentCreated",
  "Title": "Equipment Created",
  "Message": "Equipment 'CNC Machine #1' has been created",
  "IsRead": false,
  "CreatedAt": ISODate("2024-02-19T15:35:00Z"),
  "Metadata": {
    "EquipmentId": "eq-12345678-1234-1234-1234-123456789abc"
  }
}
```

**Filter for unread:**
```json
{ "IsRead": false }
```

---

## 11. Sample Curl Commands (Windows)

### 11.1 Login

```cmd
curl -X POST http://localhost:5164/api/Auth/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"testuser@gmao.com\",\"password\":\"Test@12345\"}"
```

**Save the token from response.**

---

### 11.2 Create Equipment

```cmd
curl -X POST http://localhost:5279/api/Equipment ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Test Machine\",\"serialNumber\":\"TEST-001\",\"manufacturer\":\"TestCo\",\"model\":\"T-100\",\"type\":\"Machine\",\"installationDate\":\"2024-01-01T00:00:00Z\",\"location\":\"Test Floor\"}"
```

---

### 11.3 Get All Equipment

```cmd
curl -X GET http://localhost:5279/api/Equipment ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

---

### 11.4 Create Work Order

```cmd
curl -X POST http://localhost:5280/api/WorkOrder ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE" ^
  -H "Content-Type: application/json" ^
  -d "{\"title\":\"Test Maintenance\",\"description\":\"Test work order\",\"equipmentId\":\"YOUR_EQUIPMENT_ID\",\"priority\":\"High\",\"type\":\"Corrective\",\"scheduledStartDate\":\"2024-02-25T08:00:00Z\"}"
```

---

### 11.5 Create Supplier

```cmd
curl -X POST http://localhost:5282/api/Supplier ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE" ^
  -H "Content-Type: application/json" ^
  -d "{\"companyName\":\"Test Supplier\",\"rating\":5}"
```

---

### 11.6 Create Spare Part

```cmd
curl -X POST http://localhost:5282/api/SparePart ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE" ^
  -H "Content-Type: application/json" ^
  -d "{\"partNumber\":\"TEST-001\",\"name\":\"Test Part\",\"unitPrice\":10.00,\"quantityInStock\":100,\"minimumStockLevel\":20,\"reorderLevel\":30}"
```

---

### 11.7 Adjust Stock

```cmd
curl -X POST http://localhost:5282/api/SparePart/YOUR_PART_ID/adjust-stock ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE" ^
  -H "Content-Type: application/json" ^
  -d "{\"adjustmentQuantity\":-10,\"movementType\":\"StockOut\",\"referenceType\":\"Manual\",\"notes\":\"Test adjustment\"}"
```

---

### 11.8 Get Low Stock Parts

```cmd
curl -X GET http://localhost:5282/api/SparePart/low-stock ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

---

### 11.9 Get Inventory Movements

```cmd
curl -X GET http://localhost:5282/api/InventoryMovement ^
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

---

## 12. Troubleshooting

### Issue 1: Port Already in Use

**Symptom:**
```
An attempt was made to access a socket in a way forbidden by its access permissions.
```

**Solution:**
```cmd
# Find process using the port
netstat -ano | findstr :5282

# Kill the process
taskkill /PID <process_id> /F
```

---

### Issue 2: Cannot Connect to SQL Server

**Symptom:**
```
A network-related or instance-specific error occurred while establishing a connection to SQL Server
```

**Solution:**
```cmd
# Check SQL Server container is running
docker ps | findstr sql

# Restart SQL Server container
docker restart gmao-sqlserver

# Test connection
sqlcmd -S localhost,1433 -U sa -P YourPassword
```

---

### Issue 3: RabbitMQ Not Running

**Symptom:**
```
Failed to connect to RabbitMQ: None of the specified endpoints were reachable
```

**Solution:**
```cmd
# Check RabbitMQ container
docker ps | findstr rabbitmq

# Restart RabbitMQ
docker restart gmao-rabbitmq

# Verify RabbitMQ is accessible
curl http://localhost:15672
```

---

### Issue 4: JWT Token Expired

**Symptom:**
```
401 Unauthorized
```

**Solution:**
- JWT tokens expire after 60 minutes (default)
- Get a new token by logging in again
- Copy the new token and re-authorize in Swagger

---

### Issue 5: Database Migration Errors

**Symptom:**
```
Your startup project 'X' doesn't reference Microsoft.EntityFrameworkCore.Design
```

**Solution:**
```cmd
cd D:\GMAO2.0\src\Services\Inventory\Inventory.API
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet ef database update --project ../Inventory.Infrastructure
```

---

### Issue 6: CORS Errors in Browser

**Symptom:**
```
Access to fetch at 'http://localhost:5282/api/...' from origin 'http://localhost:3000' has been blocked by CORS policy
```

**Solution:**
- Check `Program.cs` has `app.UseCors("AllowAll");`
- Verify CORS policy allows the origin
- Try using API Gateway routes instead

---

### Issue 7: FluentValidation Errors

**Symptom:**
```
400 Bad Request
{
  "errors": {
    "PartNumber": ["Part number is required"],
    "Name": ["Part name is required"]
  }
}
```

**Solution:**
- Check request body has all required fields
- Verify data types match (strings, numbers, dates)
- Check value ranges (e.g., rating must be 1-5)
- Review validator rules in `Validators/` folder

---

### Issue 8: Low Stock Event Not Firing

**Symptom:** Stock adjusted but no low stock alert in Notification console

**Possible Causes:**
1. Stock was already below minimum before adjustment
2. Event only fires when crossing threshold (old >= min, new < min)
3. RabbitMQ connection issue

**Solution:**
- Increase stock above minimum first (Stock IN)
- Then decrease below minimum (Stock OUT)
- Check RabbitMQ Management UI for message flow

---

### Issue 9: Can't See Other Tenant's Data

**Symptom:** Can't see equipment/work orders created by another user

**This is NOT a bug!**
- The system is **multi-tenant**
- Each user only sees their own tenant's data
- TenantId isolation is working correctly

**To test with multiple tenants:**
1. Register a second user
2. Login with second user
3. Create data with second user
4. Verify first user can't see second user's data

---

### Issue 10: MongoDB Connection Failed

**Symptom:**
```
A timeout occurred after 30000ms selecting a server
```

**Solution:**
```cmd
# Check MongoDB container
docker ps | findstr mongo

# Restart MongoDB
docker restart gmao-mongodb

# Connect with MongoDB Compass to verify
mongodb://localhost:27017
```

---

## 13. Success Criteria

Complete this checklist to verify the system is working:

### Core Services
- [ ] All 6 services start without errors
- [ ] All Swagger UIs are accessible
- [ ] All health checks return "healthy" status
- [ ] API Gateway health endpoint shows all 5 routes

### Authentication & Authorization
- [ ] Can register a new user
- [ ] Can login and receive JWT token
- [ ] JWT token works across all services
- [ ] Unauthorized requests (no token) return 401

### Equipment Service
- [ ] Can create equipment
- [ ] Can view equipment list
- [ ] Can get equipment by ID
- [ ] Can update equipment
- [ ] Can get equipment statistics
- [ ] Equipment creation triggers event in Notification console

### Work Order Service
- [ ] Can create work order for equipment
- [ ] Can assign work order
- [ ] Can start work order
- [ ] Can complete work order
- [ ] Can get work order statistics
- [ ] Each status change triggers event in Notification console

### Inventory Service
- [ ] Can create supplier
- [ ] Can create spare part
- [ ] Can adjust stock (IN and OUT)
- [ ] Low stock alert triggers when crossing threshold
- [ ] Can view inventory movements
- [ ] Can filter movements by part
- [ ] Can get inventory statistics
- [ ] Low stock event shows in Notification console

### API Gateway
- [ ] Can access Identity through gateway (/identity/*)
- [ ] Can access Equipment through gateway (/equipment/*)
- [ ] Can access WorkOrder through gateway (/workorder/*)
- [ ] Can access Inventory through gateway (/inventory/*)
- [ ] Gateway health endpoint shows all services

### Event-Driven Architecture
- [ ] RabbitMQ Management UI is accessible
- [ ] gmao_events exchange exists
- [ ] Events are being published (see message rates)
- [ ] Notification Service receives all events
- [ ] Notification console shows event processing

### Database Persistence
- [ ] SQL Server has 4 databases (Identity, Equipment, WorkOrder, Inventory)
- [ ] Can query users in GMAO_Identity
- [ ] Can query equipment in GMAO_Equipment
- [ ] Can query work orders in GMAO_WorkOrder
- [ ] Can query inventory in GMAO_Inventory
- [ ] MongoDB has GMAO_Notifications database
- [ ] Notifications are stored in MongoDB

### Multi-Tenancy
- [ ] Different users have different TenantIds
- [ ] Users only see their own tenant's data
- [ ] Data isolation is enforced across all services

---

## Congratulations! 🎉

If you've completed all the success criteria, your GMAO 2.0 system is **fully operational and ready for production deployment!**

### Next Steps

1. **Performance Testing:** Use tools like k6, JMeter, or Artillery to load test
2. **Security Audit:** Review JWT implementation, CORS settings, SQL injection prevention
3. **Monitoring:** Set up Application Insights, Prometheus, or Grafana
4. **CI/CD Pipeline:** Automate builds, tests, and deployments
5. **Documentation:** Create user manuals and API documentation
6. **Backup Strategy:** Implement database backup and disaster recovery

---

## Support & Resources

- **Project Repository:** D:\GMAO2.0
- **Service Logs:** Check `logs/` folder in each service directory
- **RabbitMQ Management:** http://localhost:15672
- **SQL Server:** localhost,1433 (SSMS)
- **MongoDB:** localhost:27017 (Compass)

**Happy Testing! 🚀**
