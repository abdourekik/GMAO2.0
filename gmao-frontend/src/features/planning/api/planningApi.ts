import apiClient from '@/lib/api/apiClient';

// ScheduleController [Route("api/[controller]")] → api/schedule
// Gateway: /planning/{**} → /api/{**} on localhost:5284
// Actions: GET list, stats, by id, POST, PUT, DELETE, activate, deactivate, execute

export const planningApi = {
  getAll: (params?: { page?: number; pageSize?: number; status?: string }) =>
    apiClient.get('/planning/schedule', { params }).then(r => r.data),

  getStats: () =>
    apiClient.get('/planning/schedule/stats').then(r => r.data),

  getById: (id: string) =>
    apiClient.get(`/planning/schedule/${id}`).then(r => r.data),

  create: (dto: any) =>
    apiClient.post('/planning/schedule', dto).then(r => r.data),

  update: (id: string, dto: any) =>
    apiClient.put(`/planning/schedule/${id}`, dto).then(r => r.data),

  delete: (id: string) =>
    apiClient.delete(`/planning/schedule/${id}`),

  activate: (id: string) =>
    apiClient.post(`/planning/schedule/${id}/activate`).then(r => r.data),

  deactivate: (id: string) =>
    apiClient.post(`/planning/schedule/${id}/deactivate`).then(r => r.data),

  execute: (id: string) =>
    apiClient.post(`/planning/schedule/${id}/execute`).then(r => r.data),
};
