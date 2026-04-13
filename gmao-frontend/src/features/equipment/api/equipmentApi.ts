import apiClient from '@/lib/api/apiClient';
import type { Equipment } from '@/types';

// EquipmentController [Route("api/[controller]")] → api/equipment
// Gateway: /equipment/{**} → /api/{**} on localhost:5279
// Response shape: { totalCount, equipments } (not items)

export const equipmentApi = {
  getAll: (params?: { page?: number; pageSize?: number; search?: string; status?: string; category?: string }) =>
    apiClient.get('/equipment/equipment', { params }).then(r => r.data),

  getById: (id: string) =>
    apiClient.get<Equipment>(`/equipment/equipment/${id}`).then(r => r.data),

  create: (dto: any) =>
    apiClient.post<Equipment>('/equipment/equipment', dto).then(r => r.data),

  update: (id: string, dto: any) =>
    apiClient.put<Equipment>(`/equipment/equipment/${id}`, dto).then(r => r.data),

  delete: (id: string) =>
    apiClient.delete(`/equipment/equipment/${id}`),

  getStats: () =>
    apiClient.get('/equipment/equipment/stats').then(r => r.data),
};
