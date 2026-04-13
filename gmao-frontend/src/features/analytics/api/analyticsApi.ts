import apiClient from '@/lib/api/apiClient';

// AnalyticsController [Route("api/[controller]")] → api/analytics
// Gateway: /analytics/{**} → /api/{**} on localhost:5019
// Real actions: dashboard, equipment, workorders, inventory, kpis

export const analyticsApi = {
  getDashboard: () => apiClient.get('/analytics/analytics/dashboard').then(r => r.data),
  getEquipmentAnalytics: () => apiClient.get('/analytics/analytics/equipment').then(r => r.data),
  getWorkOrderAnalytics: () => apiClient.get('/analytics/analytics/workorders').then(r => r.data),
  getInventoryAnalytics: () => apiClient.get('/analytics/analytics/inventory').then(r => r.data),
  getKPIs: () => apiClient.get('/analytics/analytics/kpis').then(r => r.data),
  getTrends: () => apiClient.get('/analytics/analytics/trends').then(r => r.data),
};
