import apiClient from '@/lib/api/apiClient';

// WebhookController  [Route("api/webhook")]  [AllowAnonymous] → gateway: /integration/webhook/...
// EmailController    [Route("api/email")]     [AllowAnonymous] → gateway: /integration/email/...
// ExportController   [Route("api/export")]    [AllowAnonymous] → gateway: /integration/export/...
//
// WebhookStatus: Active=0, Inactive=1, Error=2, Suspended=3
// DeliveryStatus: (check enum in domain)
// ExportFormat: Csv=0, Excel=1

export const integrationApi = {
  // ─── Webhooks ────────────────────────────────────────────────────────────────

  // GET /api/webhook?isActive=&status=&page=&pageSize=
  getWebhooks: (params?: { isActive?: boolean; status?: number; page?: number; pageSize?: number }) =>
    apiClient.get('/integration/webhook', { params }).then(r => r.data),

  // GET /api/webhook/{id}
  getWebhookById: (id: string) =>
    apiClient.get(`/integration/webhook/${id}`).then(r => r.data),

  // POST /api/webhook
  createWebhook: (dto: {
    name: string;
    description?: string;
    url: string;
    secret?: string;
    events: string[];
    maxRetries?: number;
    retryDelaySeconds?: number;
    customHeaders?: Record<string, string>;
  }) => apiClient.post('/integration/webhook', dto).then(r => r.data),

  // PUT /api/webhook/{id}
  updateWebhook: (id: string, dto: {
    name?: string;
    description?: string;
    url?: string;
    secret?: string;
    events?: string[];
    isActive?: boolean;
    maxRetries?: number;
    retryDelaySeconds?: number;
  }) => apiClient.put(`/integration/webhook/${id}`, dto).then(r => r.data),

  // DELETE /api/webhook/{id}
  deleteWebhook: (id: string) =>
    apiClient.delete(`/integration/webhook/${id}`),

  // POST /api/webhook/{id}/test
  testWebhook: (id: string) =>
    apiClient.post(`/integration/webhook/${id}/test`).then(r => r.data),

  // GET /api/webhook/{id}/deliveries?status=&page=&pageSize=
  getDeliveries: (id: string, params?: { status?: number; page?: number; pageSize?: number }) =>
    apiClient.get(`/integration/webhook/${id}/deliveries`, { params }).then(r => r.data),

  // ─── Email Templates ─────────────────────────────────────────────────────────

  // GET /api/email/templates?category=&isActive=&page=&pageSize=
  getEmailTemplates: (params?: { category?: string; isActive?: boolean; page?: number; pageSize?: number }) =>
    apiClient.get('/integration/email/templates', { params }).then(r => r.data),

  // POST /api/email/templates
  createEmailTemplate: (dto: {
    name: string;
    subject: string;
    body: string;
    plainTextBody?: string;
    variables?: string;
    isHtml?: boolean;
    category?: string;
  }) => apiClient.post('/integration/email/templates', dto).then(r => r.data),

  // DELETE /api/email/templates/{id}
  deleteEmailTemplate: (id: string) =>
    apiClient.delete(`/integration/email/templates/${id}`),

  // POST /api/email/send
  sendEmail: (dto: {
    to: string;
    templateId?: string;
    subject?: string;
    body?: string;
    isHtml?: boolean;
    variables?: Record<string, string>;
  }) => apiClient.post('/integration/email/send', dto).then(r => r.data),

  // ─── Export ──────────────────────────────────────────────────────────────────

  // POST /api/export/equipment   body: { data, format, columns? }
  // format: 0=Csv, 1=Excel
  exportData: (entity: 'equipment' | 'workorders' | 'inventory', data: Record<string, string>[], format: 0 | 1 = 0) =>
    apiClient.post(`/integration/export/${entity}`, { data, format }, {
      responseType: 'blob',
    }).then(r => r.data),
};

// Common event routing key patterns for webhook configuration
export const WEBHOOK_EVENT_PATTERNS = [
  'equipment.created', 'equipment.updated', 'equipment.deleted',
  'workorder.created', 'workorder.updated', 'workorder.completed',
  'inventory.adjusted', 'inventory.low_stock',
  'document.uploaded', 'document.deleted',
  'tenant.created', 'tenant.updated',
  '#',  // all events
];
