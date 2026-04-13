import apiClient from '@/lib/api/apiClient';

// DocumentController [Route("api/[controller]")] → api/document
// Gateway: /document/{**catch-all} → /api/{**catch-all} on localhost:5285
//
// DocumentCategory: Manual,TechnicalDrawing,SafetyDocument,MaintenanceProcedure,
//                   WorkOrderAttachment,Photo,Video,Report,Invoice,Certificate,Other
// DocumentEntityType: Equipment,WorkOrder,Inventory,SparePart,User,Tenant
//
// Upload: POST /api/document/upload  (multipart/form-data)
//   Fields: file, category (int), description?, tags?, entityType (int)?, entityId (guid)?, entityName?, isPublic
// Response shape: { id, originalFileName, contentType, fileSizeFormatted, categoryName, entityType, entityId, entityName, createdAt, createdBy, downloadCount }

export const documentApi = {
  // GET /api/document?category=&entityType=&entityId=&search=&page=&pageSize=
  getDocs: (params?: {
    category?: number;
    entityType?: number;
    entityId?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }) => apiClient.get('/document/document', { params }).then(r => r.data),

  // GET /api/document/stats
  getStats: () =>
    apiClient.get('/document/document/stats').then(r => r.data),

  // GET /api/document/{id}
  getById: (id: string) =>
    apiClient.get(`/document/document/${id}`).then(r => r.data),

  // GET /api/document/{id}/url  → { url, fileName, expiresAt }
  getPresignedUrl: (id: string) =>
    apiClient.get(`/document/document/${id}/url`).then(r => r.data),

  // GET /api/document/{id}/download (streams file)
  downloadUrl: (id: string) => `/document/document/${id}/download`,

  // POST /api/document/upload  (multipart/form-data)
  upload: (
    file: File,
    category: number,
    opts?: { description?: string; tags?: string; entityType?: number; entityId?: string; entityName?: string; isPublic?: boolean }
  ) => {
    const form = new FormData();
    form.append('file', file);
    form.append('category', String(category));
    if (opts?.description) form.append('description', opts.description);
    if (opts?.tags)        form.append('tags', opts.tags);
    if (opts?.entityType != null) form.append('entityType', String(opts.entityType));
    if (opts?.entityId)    form.append('entityId', opts.entityId);
    if (opts?.entityName)  form.append('entityName', opts.entityName);
    form.append('isPublic', String(opts?.isPublic ?? false));
    return apiClient.post('/document/document/upload', form, {
      headers: { 'Content-Type': 'multipart/form-data' },
    }).then(r => r.data);
  },

  // DELETE /api/document/{id}
  deleteDoc: (id: string) =>
    apiClient.delete(`/document/document/${id}`),
};

// Human-readable names for enums
export const DOCUMENT_CATEGORIES = [
  { value: 0,  label: 'Manual' },
  { value: 1,  label: 'Technical Drawing' },
  { value: 2,  label: 'Safety Document' },
  { value: 3,  label: 'Maintenance Procedure' },
  { value: 4,  label: 'Work Order Attachment' },
  { value: 5,  label: 'Photo' },
  { value: 6,  label: 'Video' },
  { value: 7,  label: 'Report' },
  { value: 8,  label: 'Invoice' },
  { value: 9,  label: 'Certificate' },
  { value: 10, label: 'Other' },
];

export const DOCUMENT_ENTITY_TYPES = [
  { value: 0, label: 'Equipment' },
  { value: 1, label: 'Work Order' },
  { value: 2, label: 'Inventory' },
  { value: 3, label: 'Spare Part' },
  { value: 4, label: 'User' },
  { value: 5, label: 'Tenant' },
];
