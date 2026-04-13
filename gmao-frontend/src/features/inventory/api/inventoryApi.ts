import apiClient from '@/lib/api/apiClient';

// SparePartController [Route("api/[controller]")] → api/sparepart
// Gateway: /inventory/{**} → /api/{**} on localhost:5282
//
// GetSpareParts params: category?, supplierId?, lowStock?, search?
// NO page/pageSize — returns ALL parts as { totalCount, spareParts }
//
// AdjustStock: POST /sparepart/{id}/adjust-stock
// InventoryMovementController → api/inventorymovement
// SupplierController → api/supplier

export const inventoryApi = {
  // Spare Parts — no pagination, backend returns everything filtered
  getParts: (params?: { search?: string; category?: string; lowStock?: boolean; supplierId?: string }) =>
    apiClient.get('/inventory/sparepart', { params }).then(r => r.data),

  getLowStock: () =>
    apiClient.get('/inventory/sparepart/low-stock').then(r => r.data),

  getStats: () =>
    apiClient.get('/inventory/sparepart/stats').then(r => r.data),

  getPartById: (id: string) =>
    apiClient.get(`/inventory/sparepart/${id}`).then(r => r.data),

  createPart: (dto: any) =>
    apiClient.post('/inventory/sparepart', dto).then(r => r.data),

  updatePart: (id: string, dto: any) =>
    apiClient.put(`/inventory/sparepart/${id}`, dto).then(r => r.data),

  deletePart: (id: string) =>
    apiClient.delete(`/inventory/sparepart/${id}`),

  // quantity > 0 = stock in, quantity < 0 = stock out
  // AdjustStockRequest uses: AdjustmentQuantity (+ = add, - = remove), Notes
  adjustStock: (id: string, adjustmentQuantity: number, notes: string) =>
    apiClient.post(`/inventory/sparepart/${id}/adjust-stock`, { adjustmentQuantity, notes }).then(r => r.data),

  // Movements
  getMovements: (params?: { sparePartId?: string }) =>
    apiClient.get('/inventory/inventorymovement', { params }).then(r => r.data),

  // Suppliers
  getSuppliers: (search?: string) =>
    apiClient.get('/inventory/supplier', { params: search ? { search } : undefined }).then(r => r.data),
};
