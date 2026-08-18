# FluentValidation Test Guide

> **Manual walkthrough, not an automated test suite.** These are the
> FluentValidation rules for Equipment, WorkOrder and Identity, with example
> requests to check each one by hand. Automated tests live in `tests/`.

This document provides test cases to verify that FluentValidation is working correctly across all services.

## 🎯 Overview

FluentValidation has been implemented in:
- ✅ Equipment Service (port 5279)
- ✅ WorkOrder Service (port 5280)
- ✅ Identity Service (port 5164)

## 📋 Test Prerequisites

1. Start infrastructure services:
   ```bash
   docker-compose up -d
   ```

2. Run all microservices (or use Visual Studio to start multiple projects)

3. Ensure you have a valid JWT token for authenticated endpoints

---

## 🧪 Test Cases

### 1. Equipment Service Validation Tests

#### Test 1.1: Create Equipment - Missing Required Name
**Endpoint:** `POST /api/equipment`

**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "",
    "status": "Active"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Name": ["Equipment name is required"]
  }
}
```

#### Test 1.2: Create Equipment - Name Too Long
**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "This is a very long equipment name that exceeds the maximum allowed length of 200 characters. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
    "status": "Active"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Name": ["Equipment name must not exceed 200 characters"]
  }
}
```

#### Test 1.3: Create Equipment - Invalid Status
**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Test Equipment",
    "status": "InvalidStatus"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Status": ["Status must be one of: Active, Inactive, Maintenance, Retired"]
  }
}
```

#### Test 1.4: Create Equipment - Negative Price
**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Test Equipment",
    "status": "Active",
    "purchasePrice": -100.50
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "PurchasePrice": ["Purchase price must be greater than or equal to 0"]
  }
}
```

#### Test 1.5: Create Equipment - Future Purchase Date
**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Test Equipment",
    "status": "Active",
    "purchaseDate": "2030-01-01"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "PurchaseDate": ["Purchase date cannot be in the future"]
  }
}
```

#### Test 1.6: Create Equipment - Valid Request ✅
**Request:**
```bash
curl -X POST http://localhost:5279/api/equipment \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "name": "Hydraulic Pump Model X100",
    "description": "High-pressure hydraulic pump for industrial use",
    "serialNumber": "HP-2024-001",
    "model": "X100",
    "manufacturer": "Bosch Rexroth",
    "purchaseDate": "2024-01-15",
    "purchasePrice": 15000.00,
    "status": "Active",
    "category": "Hydraulics",
    "location": "Production Floor - Section A"
  }'
```

**Expected Response:** `201 Created` with equipment object

---

### 2. WorkOrder Service Validation Tests

#### Test 2.1: Create WorkOrder - Missing Required Title
**Endpoint:** `POST /api/workorder`

**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "priority": "Medium"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Title": ["Work order title is required"]
  }
}
```

#### Test 2.2: Create WorkOrder - Invalid Priority
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Preventive Maintenance",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "priority": "SuperHigh"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Priority": ["Priority must be one of: Low, Medium, High, Critical"]
  }
}
```

#### Test 2.3: Create WorkOrder - Invalid Type
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Maintenance Task",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "type": "CustomType"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Type": ["Type must be one of: Corrective, Preventive, Inspection, Emergency"]
  }
}
```

#### Test 2.4: Create WorkOrder - Past Due Date
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Maintenance Task",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "dueDate": "2020-01-01"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "DueDate": ["Due date cannot be in the past"]
  }
}
```

#### Test 2.5: Create WorkOrder - Negative Estimated Hours
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Maintenance Task",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "estimatedHours": -5
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "EstimatedHours": ["Estimated hours must be greater than 0"]
  }
}
```

#### Test 2.6: Create WorkOrder - Due Date Before Start Date
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Maintenance Task",
    "equipmentId": "00000000-0000-0000-0000-000000000000",
    "equipmentName": "Test Equipment",
    "scheduledStartDate": "2026-03-15",
    "dueDate": "2026-03-10"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "DueDate": ["Due date must be after scheduled start date"]
  }
}
```

#### Test 2.7: Create WorkOrder - Valid Request ✅
**Request:**
```bash
curl -X POST http://localhost:5280/api/workorder \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Quarterly Preventive Maintenance",
    "description": "Regular inspection and servicing of hydraulic pump",
    "equipmentId": "EQUIPMENT_ID_HERE",
    "equipmentName": "Hydraulic Pump Model X100",
    "priority": "Medium",
    "type": "Preventive",
    "scheduledStartDate": "2026-03-01",
    "dueDate": "2026-03-15",
    "estimatedHours": 8
  }'
```

**Expected Response:** `201 Created` with work order object

---

### 3. Identity Service Validation Tests

#### Test 3.1: Register - Missing Email
**Endpoint:** `POST /api/auth/register`

**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "",
    "password": "Test@1234",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Email": ["Email is required"]
  }
}
```

#### Test 3.2: Register - Invalid Email Format
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "invalid-email",
    "password": "Test@1234",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Email": ["Invalid email format"]
  }
}
```

#### Test 3.3: Register - Password Too Short
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "Test@1",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Password": ["Password must be at least 8 characters long"]
  }
}
```

#### Test 3.4: Register - Password Missing Uppercase
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "test@1234",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Password": ["Password must contain at least one uppercase letter"]
  }
}
```

#### Test 3.5: Register - Password Missing Special Character
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "Test12345",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Password": ["Password must contain at least one special character"]
  }
}
```

#### Test 3.6: Register - Invalid First Name (Contains Numbers)
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "Test@1234",
    "firstName": "John123",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "FirstName": ["First name can only contain letters, spaces, hyphens, and apostrophes"]
  }
}
```

#### Test 3.7: Register - Multiple Validation Errors
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "invalid-email",
    "password": "weak",
    "firstName": "",
    "lastName": "",
    "tenantId": "00000000-0000-0000-0000-000000000000"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Email": ["Invalid email format"],
    "Password": [
      "Password must be at least 8 characters long",
      "Password must contain at least one uppercase letter",
      "Password must contain at least one digit",
      "Password must contain at least one special character"
    ],
    "FirstName": ["First name is required"],
    "LastName": ["Last name is required"]
  }
}
```

#### Test 3.8: Register - Valid Request ✅
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass@123",
    "firstName": "John",
    "lastName": "Doe",
    "tenantId": "00000000-0000-0000-0000-000000000001"
  }'
```

**Expected Response:** `200 OK` with success message

#### Test 3.9: Login - Missing Email
**Endpoint:** `POST /api/auth/login`

**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "",
    "password": "Test@1234"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Email": ["Email is required"]
  }
}
```

#### Test 3.10: Login - Invalid Email Format
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "not-an-email",
    "password": "Test@1234"
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Email": ["Invalid email format"]
  }
}
```

#### Test 3.11: Login - Missing Password
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": ""
  }'
```

**Expected Response:** `400 Bad Request`
```json
{
  "errors": {
    "Password": ["Password is required"]
  }
}
```

#### Test 3.12: Login - Valid Request ✅
**Request:**
```bash
curl -X POST http://localhost:5164/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass@123"
  }'
```

**Expected Response:** `200 OK` with JWT token

---

## 📊 Validation Summary

### Equipment Service Validators
- ✅ **CreateEquipmentRequestValidator**
  - Name: Required, MaxLength(200)
  - Status: Required, Must be valid enum value
  - PurchasePrice: >= 0 when provided
  - PurchaseDate: Cannot be in future
  - Serial Number, Model, Manufacturer: MaxLength(100)
  - Location: MaxLength(200)
  - Category: MaxLength(100)
  - Notes: MaxLength(2000)

- ✅ **UpdateEquipmentRequestValidator**
  - Same as Create + additional maintenance date validations
  - NextMaintenanceDate must be after LastMaintenanceDate

### WorkOrder Service Validators
- ✅ **CreateWorkOrderRequestValidator**
  - Title: Required, MaxLength(200)
  - EquipmentId: Required (Guid)
  - Priority: Required, Must be: Low/Medium/High/Critical
  - Type: Required, Must be: Corrective/Preventive/Inspection/Emergency
  - ScheduledStartDate: Cannot be in past
  - DueDate: Cannot be in past, Must be after ScheduledStartDate
  - EstimatedHours: > 0 and <= 1000
  - Notes: MaxLength(2000)

- ✅ **UpdateWorkOrderRequestValidator**
  - Same as Create (without EquipmentId requirement)

### Identity Service Validators
- ✅ **RegisterRequestValidator**
  - Email: Required, Valid format, MaxLength(256)
  - Password: Required, MinLength(8), Must contain:
    - Uppercase letter
    - Lowercase letter
    - Digit
    - Special character
  - FirstName: Required, MaxLength(100), Letters/spaces/hyphens only
  - LastName: Required, MaxLength(100), Letters/spaces/hyphens only
  - TenantId: Required

- ✅ **LoginRequestValidator**
  - Email: Required, Valid format
  - Password: Required

---

## 🎯 Benefits of FluentValidation

1. **Consistent Validation:** Same rules applied across all entry points
2. **Clear Error Messages:** User-friendly validation messages
3. **Automatic API Responses:** 400 Bad Request with detailed error object
4. **Type Safety:** Compile-time checking of validation rules
5. **Testability:** Validators can be unit tested independently
6. **Maintainability:** Centralized validation logic
7. **Swagger Integration:** Validation rules appear in OpenAPI documentation

---

## 🔧 Troubleshooting

### Validation Not Working?

1. **Check Package Installation:**
   ```bash
   dotnet list package | grep FluentValidation
   ```
   Should show: `FluentValidation.AspNetCore 11.3.0`

2. **Verify Registration in Program.cs:**
   ```csharp
   builder.Services.AddFluentValidationAutoValidation();
   builder.Services.AddValidatorsFromAssemblyContaining<Program>();
   ```

3. **Ensure Validators are in Correct Namespace:**
   - Equipment: `Equipment.API.Validators`
   - WorkOrder: `WorkOrder.API.Validators`
   - Identity: `Identity.API.Validators`

4. **Check Controller Model State:**
   Controllers automatically return 400 Bad Request when ModelState is invalid.

---

## 📝 Next Steps

1. **Add Unit Tests for Validators:**
   ```csharp
   [Fact]
   public void Should_Have_Error_When_Name_Is_Empty()
   {
       var validator = new CreateEquipmentRequestValidator();
       var request = new CreateEquipmentRequest { Name = "" };
       var result = validator.TestValidate(request);
       result.ShouldHaveValidationErrorFor(x => x.Name);
   }
   ```

2. **Add Integration Tests:** Test complete API flow with validation

3. **Monitor Validation Errors:** Add logging to track common validation failures

4. **Update Documentation:** Keep validation rules documented for frontend developers

---

**Created:** February 2026
**Author:** Abderrahmen REKIK
**Project:** GMAO 2.0 - PFE
