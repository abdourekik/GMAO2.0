import apiClient from '@/lib/api/apiClient';

// TenantController [Route("api/[controller]")] → api/tenant  [AllowAnonymous]
// TenantSettingsController [Route("api/tenant/{tenantId:guid}/settings")]  [AllowAnonymous]
// Gateway: /tenant/{**} → /api/{**} on localhost:5286
//
// TenantStatus: Active,Suspended,Inactive,Trial,Expired,PendingSetup
// SubscriptionPlan: Free,Starter,Professional,Enterprise,Custom

export const tenantApi = {
  // GET /api/tenant?status=&subscriptionPlan=&search=&page=&pageSize=
  getTenants: (params?: {
    status?: string;
    subscriptionPlan?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }) => apiClient.get('/tenant/tenant', { params }).then(r => r.data),

  // GET /api/tenant/stats
  getStats: () =>
    apiClient.get('/tenant/tenant/stats').then(r => r.data),

  // GET /api/tenant/{id}
  getById: (id: string) =>
    apiClient.get(`/tenant/tenant/${id}`).then(r => r.data),

  // POST /api/tenant
  create: (dto: {
    name: string;
    displayName: string;
    contactEmail: string;
    contactPhone?: string;
    subscriptionPlan: number;
  }) => apiClient.post('/tenant/tenant', dto).then(r => r.data),

  // PUT /api/tenant/{id}
  update: (id: string, dto: {
    displayName?: string;
    description?: string;
    contactEmail?: string;
    contactPhone?: string;
    contactPerson?: string;
    timezone?: string;
    currency?: string;
    language?: string;
    country?: string;
    city?: string;
  }) => apiClient.put(`/tenant/tenant/${id}`, dto).then(r => r.data),

  // DELETE /api/tenant/{id}
  deleteTenant: (id: string) =>
    apiClient.delete(`/tenant/tenant/${id}`),

  // POST /api/tenant/{id}/activate
  activate: (id: string) =>
    apiClient.post(`/tenant/tenant/${id}/activate`).then(r => r.data),

  // POST /api/tenant/{id}/suspend
  suspend: (id: string, reason?: string) =>
    apiClient.post(`/tenant/tenant/${id}/suspend`, { reason }).then(r => r.data),

  // PUT /api/tenant/{id}/subscription
  updateSubscription: (id: string, subscriptionPlan: number, effectiveDate?: string) =>
    apiClient.put(`/tenant/tenant/${id}/subscription`, { subscriptionPlan, effectiveDate }).then(r => r.data),

  // GET /api/tenant/{id}/features
  getFeatures: (id: string) =>
    apiClient.get(`/tenant/tenant/${id}/features`).then(r => r.data),

  // GET /api/tenant/{id}/usage
  getUsage: (id: string) =>
    apiClient.get(`/tenant/tenant/${id}/usage`).then(r => r.data),

  // GET /api/tenant/{tenantId}/settings
  getSettings: (tenantId: string, category?: string) =>
    apiClient.get(`/tenant/tenant/${tenantId}/settings`, { params: category ? { category } : undefined }).then(r => r.data),

  // POST /api/tenant/{tenantId}/settings  (upsert)
  upsertSetting: (tenantId: string, dto: { key: string; value: string; category?: string; description?: string; isEncrypted?: boolean; isPublic?: boolean }) =>
    apiClient.post(`/tenant/tenant/${tenantId}/settings`, dto).then(r => r.data),

  // DELETE /api/tenant/{tenantId}/settings/{key}
  deleteSetting: (tenantId: string, key: string) =>
    apiClient.delete(`/tenant/tenant/${tenantId}/settings/${key}`),
};

export const SUBSCRIPTION_PLANS = [
  { value: 0, label: 'Free' },
  { value: 1, label: 'Starter' },
  { value: 2, label: 'Professional' },
  { value: 3, label: 'Enterprise' },
  { value: 4, label: 'Custom' },
];

export const TENANT_STATUSES = [
  { value: 'Active',       label: 'Active',        color: 'bg-emerald-100 text-emerald-700' },
  { value: 'Suspended',    label: 'Suspended',     color: 'bg-orange-100 text-orange-700' },
  { value: 'Inactive',     label: 'Inactive',      color: 'bg-slate-100 text-slate-600' },
  { value: 'Trial',        label: 'Trial',         color: 'bg-blue-100 text-blue-700' },
  { value: 'Expired',      label: 'Expired',       color: 'bg-red-100 text-red-700' },
  { value: 'PendingSetup', label: 'Pending Setup', color: 'bg-amber-100 text-amber-700' },
];
