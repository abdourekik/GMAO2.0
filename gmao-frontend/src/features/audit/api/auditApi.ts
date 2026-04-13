import apiClient from '@/lib/api/apiClient';

// AuditController  [Route("api/audit")]   → gateway: /audit/audit/...
// SecurityController [Route("api/security")] → gateway: /audit/security/...
//
// AuditController: [AllowAnonymous] — no auth needed
// ActionType:  Create,Read,Update,Delete,Login,Logout,Export,Import,Approve,Reject,Assign,Complete,Cancel,Archive,Restore
// EntityType:  User,Equipment,WorkOrder,Inventory,SparePart,Document,Schedule,Tenant,Settings,Report,Notification
// Severity:    Info,Warning,Error,Critical

export const auditApi = {
  // GET /api/audit?userId=&entityType=&action=&serviceName=&from=&to=&success=&page=&pageSize=
  getLogs: (params?: {
    userId?: string;
    entityType?: string;
    action?: string;
    serviceName?: string;
    from?: string;
    to?: string;
    success?: boolean;
    page?: number;
    pageSize?: number;
  }) => apiClient.get('/audit/audit', { params }).then(r => r.data),

  // GET /api/audit/stats?from=&to=
  getStats: (params?: { from?: string; to?: string }) =>
    apiClient.get('/audit/audit/stats', { params }).then(r => r.data),

  // GET /api/audit/{id}
  getById: (id: string) =>
    apiClient.get(`/audit/audit/${id}`).then(r => r.data),

  // GET /api/audit/search?query=&entityType=&action=&...&page=&pageSize=
  search: (params?: {
    query?: string;
    entityType?: string;
    action?: string;
    serviceName?: string;
    from?: string;
    to?: string;
    success?: boolean;
    page?: number;
    pageSize?: number;
  }) => apiClient.get('/audit/audit/search', { params }).then(r => r.data),

  // GET /api/audit/export (returns CSV blob)
  exportUrl: (params?: {
    entityType?: string;
    action?: string;
    from?: string;
    to?: string;
  }) => {
    const q = new URLSearchParams();
    if (params?.entityType) q.set('entityType', params.entityType);
    if (params?.action)     q.set('action', params.action);
    if (params?.from)       q.set('from', params.from);
    if (params?.to)         q.set('to', params.to);
    return `/audit/audit/export?${q.toString()}`;
  },

  // GET /api/security/events
  getSecurityEvents: (params?: {
    eventType?: string;
    severity?: string;
    from?: string;
    to?: string;
    page?: number;
    pageSize?: number;
  }) => apiClient.get('/audit/security/events', { params }).then(r => r.data),

  // GET /api/security/stats
  getSecurityStats: (params?: { from?: string; to?: string }) =>
    apiClient.get('/audit/security/stats', { params }).then(r => r.data),

  // GET /api/security/alerts
  getSecurityAlerts: (params?: { from?: string; to?: string; page?: number; pageSize?: number }) =>
    apiClient.get('/audit/security/alerts', { params }).then(r => r.data),
};
