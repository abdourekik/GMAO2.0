import apiClient from '@/lib/api/apiClient';

// WorkOrderController [Route("api/[controller]")] → api/workorder
// Gateway: /workorder/{**} → /api/{**} on localhost:5280
// Actions: GET list, by id, POST, PUT, DELETE, assign, start, complete, stats

export const workOrderApi = {
  getAll: (params?: { page?: number; pageSize?: number; status?: string; priority?: string }) =>
    apiClient.get('/workorder/workorder', { params }).then(r => r.data),

  getById: (id: string) =>
    apiClient.get(`/workorder/workorder/${id}`).then(r => r.data),

  create: (dto: any) =>
    apiClient.post('/workorder/workorder', dto).then(r => r.data),

  update: (id: string, dto: any) =>
    apiClient.put(`/workorder/workorder/${id}`, dto).then(r => r.data),

  delete: (id: string) =>
    apiClient.delete(`/workorder/workorder/${id}`),

  assign: (id: string, assignedToId: string) =>
    apiClient.post(`/workorder/workorder/${id}/assign`, { assignedToId }).then(r => r.data),

  start: (id: string) =>
    apiClient.post(`/workorder/workorder/${id}/start`).then(r => r.data),

  complete: (id: string, dto: { actualDuration?: number; notes?: string }) =>
    apiClient.post(`/workorder/workorder/${id}/complete`, dto).then(r => r.data),

  getStats: () =>
    apiClient.get('/workorder/workorder/stats').then(r => r.data),
};
