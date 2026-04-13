import apiClient from '@/lib/api/apiClient';
import type { Notification, PagedResult } from '@/types';

// NotificationsController [Route("api/[controller]")] → api/notifications
// Gateway: /notifications/{**} → /api/{**} on localhost:5281
// TenantId is extracted server-side from JWT claims — no query param needed

export const notificationsApi = {
  getAll: (params?: { page?: number; pageSize?: number; isRead?: boolean }) =>
    apiClient.get<PagedResult<Notification>>('/notifications/notifications', {
      params,
    }).then(r => r.data),

  getUnread: () =>
    apiClient.get<Notification[]>('/notifications/notifications/unread')
      .then(r => r.data),

  // Actual route is /count not /unread-count
  // Backend returns { unreadCount: number }
  getUnreadCount: () =>
    apiClient.get<{ unreadCount: number }>('/notifications/notifications/count')
      .then(r => r.data.unreadCount),

  markAsRead: (id: string) =>
    apiClient.put(`/notifications/notifications/${id}/read`).then(r => r.data),

  // No bulk endpoint in backend — stub for UI compatibility
  markAllAsRead: () => Promise.resolve(undefined),
};
