import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Bell, BellOff, CheckCheck } from 'lucide-react';
import { notificationsApi } from '@/features/notifications/api/notificationsApi';

export function NotificationsPage() {
  const qc = useQueryClient();

  const { data, isLoading } = useQuery({
    queryKey: ['notifications'],
    queryFn: () => notificationsApi.getAll(),
    retry: 1,
  });

  const markRead = useMutation({
    mutationFn: (id: string) => notificationsApi.markAsRead(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['notifications'] }),
  });

  const markAllRead = useMutation({
    mutationFn: () => notificationsApi.markAllAsRead(),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['notifications'] }),
  });

  // Backend may return array directly or { notifications, totalCount }
  const items: any[] = Array.isArray(data)
    ? data
    : (data as any)?.notifications ?? (data as any)?.items ?? [];

  const unreadCount = items.filter(n => !n.isRead).length;

  const TYPE_ICON: Record<string, string> = {
    WorkOrderCreated:   '🔧',
    WorkOrderCompleted: '✅',
    LowStock:           '📦',
    MaintenanceDue:     '🗓️',
    EquipmentAlert:     '⚠️',
    SystemAlert:        '🔔',
  };

  const TYPE_COLOR: Record<string, string> = {
    WorkOrderCreated:   'bg-blue-50 border-blue-100',
    WorkOrderCompleted: 'bg-emerald-50 border-emerald-100',
    LowStock:           'bg-amber-50 border-amber-100',
    MaintenanceDue:     'bg-purple-50 border-purple-100',
    EquipmentAlert:     'bg-red-50 border-red-100',
    SystemAlert:        'bg-slate-50 border-slate-100',
  };

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Notifications</h1>
          <p className="text-sm text-slate-500">
            {unreadCount > 0 ? `${unreadCount} unread` : 'All caught up'}
          </p>
        </div>
        {unreadCount > 0 && (
          <button
            onClick={() => markAllRead.mutate()}
            disabled={markAllRead.isPending}
            className="flex items-center gap-2 px-3 py-1.5 text-sm text-slate-600 border border-slate-200 rounded-lg hover:bg-slate-50 disabled:opacity-50"
          >
            <CheckCheck size={15} />
            Mark all read
          </button>
        )}
      </div>

      {isLoading ? (
        <div className="space-y-3">
          {Array.from({ length: 5 }).map((_, i) => (
            <div key={i} className="h-16 bg-slate-100 rounded-xl animate-pulse" />
          ))}
        </div>
      ) : items.length === 0 ? (
        <div className="flex flex-col items-center gap-3 py-24 text-slate-400">
          <div className="w-16 h-16 rounded-full bg-slate-100 flex items-center justify-center">
            <BellOff size={28} />
          </div>
          <p className="font-medium">No notifications</p>
          <p className="text-sm">You're all caught up!</p>
        </div>
      ) : (
        <div className="space-y-2">
          {items.map(n => (
            <div
              key={n.id}
              className={`flex items-start gap-4 p-4 rounded-xl border transition-colors ${
                n.isRead
                  ? 'bg-white border-slate-100'
                  : (TYPE_COLOR[n.type] ?? 'bg-blue-50 border-blue-100')
              }`}
            >
              <div className="w-9 h-9 rounded-full bg-white border border-slate-200 flex items-center justify-center text-base flex-shrink-0 shadow-sm">
                {TYPE_ICON[n.type] ?? '🔔'}
              </div>
              <div className="flex-1 min-w-0">
                <p className={`text-sm ${n.isRead ? 'text-slate-600' : 'text-slate-800 font-medium'}`}>
                  {n.message ?? n.title ?? n.content ?? 'Notification'}
                </p>
                <p className="text-xs text-slate-400 mt-0.5">
                  {(n.receivedAt ?? n.createdAt) ? new Date(n.receivedAt ?? n.createdAt).toLocaleString() : ''}
                  {n.type && <span className="ml-2 text-slate-300">· {n.eventType ?? n.type}</span>}
                </p>
              </div>
              {!n.isRead && (
                <button
                  onClick={() => markRead.mutate(n.id)}
                  disabled={markRead.isPending}
                  className="flex-shrink-0 p-1.5 text-slate-400 hover:text-blue-600 hover:bg-white rounded-lg transition-colors"
                  title="Mark as read"
                >
                  <Bell size={15} />
                </button>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
