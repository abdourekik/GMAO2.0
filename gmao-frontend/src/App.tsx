import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Toaster } from 'sonner';

import { useAuthStore } from '@/features/auth/stores/authStore';
import { MainLayout } from '@/components/layout/MainLayout';

import { LoginPage }         from '@/app/auth/LoginPage';
import { RegisterPage }      from '@/app/auth/RegisterPage';
import { UnauthorizedPage }  from '@/app/auth/UnauthorizedPage';
import { DashboardPage }     from '@/app/dashboard/DashboardPage';
import { EquipmentPage }     from '@/app/equipment/EquipmentPage';
import { WorkOrdersPage }    from '@/app/workorders/WorkOrdersPage';
import { InventoryPage }     from '@/app/inventory/InventoryPage';
import { PlanningPage }      from '@/app/planning/PlanningPage';
import AnalyticsDashboard    from '@/features/analytics/pages/AnalyticsDashboard';
import { NotificationsPage } from '@/app/notifications/NotificationsPage';
import { SettingsPage }      from '@/app/settings/SettingsPage';
import { AuditPage }         from '@/app/audit/AuditPage';
import { DocumentsPage }     from '@/app/documents/DocumentsPage';
import { TenantPage }        from '@/app/tenant/TenantPage';
import { IntegrationPage }   from '@/app/integration/IntegrationPage';
import AiAssistantPage       from '@/app/ai/AiAssistantPage';

const qc = new QueryClient({
  defaultOptions: { queries: { staleTime: 5 * 60_000, retry: 1 } },
});

function AuthGuard({ children }: { children: React.ReactNode }) {
  const isAuthenticated = useAuthStore(s => s.isAuthenticated);
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" replace />;
}

function RoleGuard({ children, roles }: { children: React.ReactNode; roles: string[] }) {
  const user = useAuthStore(s => s.user);
  if (!user || !roles.includes(user.role)) return <Navigate to="/unauthorized" replace />;
  return <>{children}</>;
}

export default function App() {
  return (
    <QueryClientProvider client={qc}>
      <BrowserRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
        <Routes>
          <Route path="/login"    element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/" element={<AuthGuard><MainLayout /></AuthGuard>}>
            <Route index element={<Navigate to="/dashboard" replace />} />
            <Route path="dashboard"     element={<DashboardPage />} />
            <Route path="equipment"     element={<EquipmentPage />} />
            <Route path="workorders"    element={<WorkOrdersPage />} />
            <Route path="inventory"     element={<InventoryPage />} />
            <Route path="planning"      element={<PlanningPage />} />
            <Route path="analytics"     element={<AnalyticsDashboard />} />
            <Route path="notifications" element={<NotificationsPage />} />
            <Route path="settings"      element={<SettingsPage />} />
            <Route path="audit"       element={<RoleGuard roles={['Admin','Manager']}><AuditPage /></RoleGuard>} />
            <Route path="documents"   element={<DocumentsPage />} />
            <Route path="tenants"     element={<RoleGuard roles={['Admin']}><TenantPage /></RoleGuard>} />
            <Route path="integration" element={<RoleGuard roles={['Admin']}><IntegrationPage /></RoleGuard>} />
            <Route path="ai"          element={<AiAssistantPage />} />
          </Route>
          <Route path="unauthorized" element={<UnauthorizedPage />} />
          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </BrowserRouter>
      <Toaster richColors position="top-right" />
    </QueryClientProvider>
  );
}
