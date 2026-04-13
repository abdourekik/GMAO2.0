# 📄 DOCUMENT SERVICE - COMPLETE SETUP GUIDE

Document Service foundation is READY! Use Claude Code to complete it.

## 🎯 WHAT'S INCLUDED (12 FILES)

✅ **Document.Domain/** (Complete!)
  - Entities: BaseEntity, DocumentFile, Folder
  - Enums: DocumentCategory, DocumentEntityType, StorageProvider
  - Events: DocumentUploaded, Downloaded, Deleted

✅ **Document.Infrastructure/** (Complete!)
  - Data: DocumentDbContext, DbContextFactory
  - Services: IFileStorageService, MinIOFileStorageService
  - Messaging: IMessagePublisher, MessagePublisher

⏳ **Document.API/** (Needs completion via Claude Code)

---

## 🚀 CLAUDE CODE PROMPT

Run this in Claude Code to complete the service:

```
Complete the Document Service at D:\GMAO2.0\src\Services\Document

I need you to create the API layer with these files:

1. **Document.API/Controllers/DocumentController.cs**
   Endpoints:
   - POST /api/document/upload (multipart/form-data)
   - GET /api/document (list with filters: category, entityType, entityId, search)
   - GET /api/document/{id} (get metadata)
   - GET /api/document/{id}/download (stream file)
   - GET /api/document/{id}/url (presigned URL)
   - DELETE /api/document/{id} (soft delete)
   - GET /api/document/stats (file count, total size by category)

2. **Document.API/Models/UploadDocumentRequest.cs**
   Properties: file (IFormFile), category, description, tags, entityType, entityId

3. **Document.API/Models/DocumentResponse.cs**
   Response DTO with FromEntity() mapper

4. **Document.API/Middleware/CorrelationIdMiddleware.cs**

5. **Document.API/Middleware/GlobalExceptionMiddleware.cs**

6. **Document.API/Models/ErrorResponse.cs**

7. **Document.API/Program.cs**
   Configuration:
   - Serilog logging
   - DocumentDbContext registration
   - MinIOFileStorageService registration
   - JWT authentication (same as other services)
   - File upload limits (50MB)
   - CORS enabled
   - Health checks
   - Auto migrations

8. **Document.API/appsettings.json**
   Sections:
   - ConnectionStrings (DefaultConnection to GMAO_Document)
   - JwtSettings (same as other services)
   - RabbitMQ settings
   - MinIO settings (Endpoint, AccessKey, SecretKey, UseSSL)
   - FileUpload (MaxFileSizeBytes, AllowedExtensions)

9. **Document.API/Properties/launchSettings.json**
   Port: 5285 (HTTP), 7285 (HTTPS)

10. **All .csproj files**
    Packages needed:
    - Document.Infrastructure: EF Core, Minio (MinIO SDK), RabbitMQ.Client
    - Document.API: Serilog, JWT, Swagger, FluentValidation, HealthChecks

11. **Update API Gateway**
    Add document-route to D:\GMAO2.0\src\ApiGateway\appsettings.json

IMPORTANT:
- Use the same patterns as Analytics and Planning services
- Handle file uploads securely with size validation
- Generate unique filenames (GUID-based) to prevent conflicts
- Calculate SHA256 hash for deduplication
- Publish events after upload/download/delete
- Return presigned URLs for downloads (expires in 1 hour)
- Support filtering by entity (Equipment, WorkOrder)
```

---

## 📦 AFTER CLAUDE CODE COMPLETES

### 1. Install MinIO (Docker)

```bash
# Add to docker-compose.yml or run standalone:
docker run -d \
  --name minio \
  -p 9000:9000 \
  -p 9001:9001 \
  -e MINIO_ROOT_USER=minioadmin \
  -e MINIO_ROOT_PASSWORD=minioadmin \
  minio/minio server /data --console-address ":9001"
```

**MinIO Console:** http://localhost:9001
**MinIO API:** http://localhost:9000

### 2. Create Migrations

```powershell
cd D:\GMAO2.0\src\Services\Document\Document.API

dotnet ef migrations add InitialCreate --project ..\Document.Infrastructure --context DocumentDbContext

dotnet ef database update --project ..\Document.Infrastructure --context DocumentDbContext
```

### 3. Run Service

```powershell
dotnet run
# → http://localhost:5285/swagger
```

---

## 🧪 TESTING

### 1. Upload Document

**POST /api/document/upload**

Use Swagger file upload or:

```bash
curl -X POST http://localhost:5285/api/document/upload \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -F "file=@manual.pdf" \
  -F "category=0" \
  -F "description=Equipment Manual" \
  -F "entityType=0" \
  -F "entityId=YOUR_EQUIPMENT_ID"
```

### 2. Download Document

**GET /api/document/{id}/download**

Returns file stream

### 3. Get Presigned URL

**GET /api/document/{id}/url**

Returns temporary download URL (expires in 1 hour)

---

## ✅ FEATURES

- ✅ File upload (PDF, images, documents)
- ✅ MinIO S3-compatible storage
- ✅ Presigned download URLs
- ✅ Link files to Equipment/WorkOrders
- ✅ File metadata & versioning
- ✅ Category-based organization
- ✅ Search & filtering
- ✅ File size validation
- ✅ SHA256 hash for deduplication
- ✅ Download tracking
- ✅ Soft delete with retention
- ✅ Event-driven notifications

---

## 🎯 TECH STACK

- .NET 9 Clean Architecture
- SQL Server (GMAO_Document)
- MinIO (S3-compatible storage)
- RabbitMQ (event messaging)
- JWT Authentication
- Port: 5285

---

## 📊 PROGRESS

After completing Document Service:
**9/12 services (75%) complete!** 🎉

Remaining: Tenant, Audit, Integration
