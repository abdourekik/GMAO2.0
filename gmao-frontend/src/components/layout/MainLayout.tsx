import { useState, useEffect } from 'react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { Zap, LayoutDashboard, Wrench, ClipboardList, Package, Calendar, BarChart3, Bell, Settings, LogOut, ChevronRight, Menu, X, Shield, FileText, Building2, Plug, Bot } from 'lucide-react';
import { useAuthStore } from '@/features/auth/stores/authStore';
import { notificationsApi } from '@/features/notifications/api/notificationsApi';
import { useNotificationHub } from '@/hooks/useNotificationHub';

const ALL_NAV = [
  { to: '/dashboard',   icon: LayoutDashboard, label: 'Dashboard',   roles: ['Admin','Manager','Technician'] },
  { to: '/equipment',   icon: Wrench,           label: 'Equipment',   roles: ['Admin','Manager','Technician'] },
  { to: '/workorders',  icon: ClipboardList,    label: 'Work Orders', roles: ['Admin','Manager','Technician'] },
  { to: '/inventory',   icon: Package,          label: 'Inventory',   roles: ['Admin','Manager','Technician'] },
  { to: '/planning',    icon: Calendar,         label: 'Planning',    roles: ['Admin','Manager','Technician'] },
  { to: '/analytics',   icon: BarChart3,        label: 'Analytics',   roles: ['Admin','Manager','Technician'] },
  { to: '/documents',   icon: FileText,         label: 'Documents',   roles: ['Admin','Manager','Technician'] },
  { to: '/audit',       icon: Shield,           label: 'Audit Trail', roles: ['Admin','Manager'] },
  { to: '/tenants',     icon: Building2,        label: 'Tenants',     roles: ['Admin'] },
  { to: '/integration', icon: Plug,             label: 'Integration', roles: ['Admin'] },
  { to: '/ai',          icon: Bot,              label: 'AI Assistant', roles: ['Admin','Manager','Technician'] },
];

export function MainLayout() {
  const navigate = useNavigate();
  const { user, logout, token } = useAuthStore();
  const NAV = ALL_NAV.filter(item => !user || item.roles.includes(user.role));
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [showToast, setShowToast] = useState(false);

  const { unreadCount, setUnreadCount, lastNotification } = useNotificationHub(token);

  // Seed the initial unread count from REST API
  useEffect(() => {
    notificationsApi.getUnreadCount()
      .then(count => setUnreadCount(typeof count === 'number' ? count : 0))
      .catch(() => {});
  }, []);

  // Show toast for 3 seconds when a new notification arrives
  useEffect(() => {
    if (!lastNotification) return;
    setShowToast(true);
    const id = setTimeout(() => setShowToast(false), 3000);
    return () => clearTimeout(id);
  }, [lastNotification]);

  const unread = unreadCount;

  const handleLogout = () => { logout(); navigate('/login'); };
  const initials = user ? `${user.firstName[0]}${user.lastName[0]}`.toUpperCase() : '??';

  const SidebarContent = () => (
    <div className="flex flex-col h-full">
      <div className="flex items-center gap-3 px-4 py-5 border-b border-slate-700/50">
        <div className="w-8 h-8 bg-blue-500 rounded-lg flex items-center justify-center flex-shrink-0">
          <Zap size={18} className="text-white" />
        </div>
        <div>
          <p className="text-white font-bold text-sm leading-tight">GMAO 2.0</p>
          <p className="text-slate-400 text-xs">Maintenance System</p>
        </div>
      </div>

      <nav className="flex-1 px-3 py-4 space-y-0.5 overflow-y-auto">
        {NAV.map(({ to, icon: Icon, label }) => (
          <NavLink key={to} to={to} onClick={() => setSidebarOpen(false)}
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors ${
                isActive ? 'bg-blue-600 text-white' : 'text-slate-400 hover:bg-slate-800 hover:text-slate-100'
              }`}>
            {({ isActive }) => (
              <>
                <Icon size={18} className="flex-shrink-0" />
                <span className="flex-1">{label}</span>
                {isActive && <ChevronRight size={14} />}
              </>
            )}
          </NavLink>
        ))}

        <div className="pt-2 mt-2 border-t border-slate-700/50">
          <NavLink to="/notifications" onClick={() => setSidebarOpen(false)}
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors ${
                isActive ? 'bg-blue-600 text-white' : 'text-slate-400 hover:bg-slate-800 hover:text-slate-100'
              }`}>
            {({ isActive }) => (
              <>
                <Bell size={18} className="flex-shrink-0" />
                <span className="flex-1">Notifications</span>
                {unread > 0 && (
                  <span className="bg-red-500 text-white text-xs font-bold px-1.5 py-0.5 rounded-full min-w-[18px] text-center">
                    {unread > 99 ? '99+' : unread}
                  </span>
                )}
                {isActive && unread === 0 && <ChevronRight size={14} />}
              </>
            )}
          </NavLink>

          <NavLink to="/settings" onClick={() => setSidebarOpen(false)}
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors ${
                isActive ? 'bg-blue-600 text-white' : 'text-slate-400 hover:bg-slate-800 hover:text-slate-100'
              }`}>
            <Settings size={18} />
            <span className="flex-1">Settings</span>
          </NavLink>
        </div>
      </nav>

      <div className="px-3 py-4 border-t border-slate-700/50">
        <div className="flex items-center gap-3 px-2 mb-2">
          <div className="w-8 h-8 bg-blue-500 rounded-full flex items-center justify-center flex-shrink-0">
            <span className="text-white text-xs font-bold">{initials}</span>
          </div>
          <div className="flex-1 min-w-0">
            <p className="text-slate-200 text-sm font-medium truncate">{user?.firstName} {user?.lastName}</p>
            <p className="text-slate-500 text-xs truncate">{user?.role ?? 'User'}</p>
          </div>
        </div>
        <button onClick={handleLogout}
          className="w-full flex items-center gap-2 px-3 py-2 text-slate-400 hover:text-red-400 hover:bg-slate-800 rounded-lg text-sm transition-colors">
          <LogOut size={16} />
          Sign out
        </button>
      </div>
    </div>
  );

  return (
    <>
    {showToast && (
      <div className="fixed bottom-4 right-4 bg-white border border-gray-200 rounded-xl shadow-lg p-4 max-w-sm z-50 animate-pulse">
        <div className="flex items-center gap-3">
          <div className="w-2 h-2 bg-blue-500 rounded-full flex-shrink-0"></div>
          <div>
            <p className="text-sm font-medium text-gray-800">New Notification</p>
            <p className="text-xs text-gray-500">{lastNotification?.message}</p>
          </div>
        </div>
      </div>
    )}
    <div className="flex h-screen bg-slate-50 overflow-hidden">
      <aside className="hidden lg:flex w-60 flex-col bg-slate-900 flex-shrink-0">
        <SidebarContent />
      </aside>

      {sidebarOpen && (
        <div className="lg:hidden fixed inset-0 z-40 flex">
          <div className="fixed inset-0 bg-black/50" onClick={() => setSidebarOpen(false)} />
          <aside className="relative w-64 bg-slate-900 flex flex-col z-50">
            <button onClick={() => setSidebarOpen(false)} className="absolute top-3 right-3 text-slate-400 hover:text-white p-1">
              <X size={20} />
            </button>
            <SidebarContent />
          </aside>
        </div>
      )}

      <div className="flex-1 flex flex-col min-w-0 overflow-hidden">
        <header className="lg:hidden flex items-center gap-3 px-4 py-3 bg-white border-b border-slate-200">
          <button onClick={() => setSidebarOpen(true)} className="text-slate-600 hover:text-slate-800">
            <Menu size={22} />
          </button>
          <div className="flex items-center gap-2">
            <div className="w-6 h-6 bg-blue-500 rounded flex items-center justify-center">
              <Zap size={13} className="text-white" />
            </div>
            <span className="font-bold text-slate-800 text-sm">GMAO 2.0</span>
          </div>
        </header>
        <main className="flex-1 overflow-y-auto">
          <Outlet />
        </main>
      </div>
    </div>
    </>
  );
}
