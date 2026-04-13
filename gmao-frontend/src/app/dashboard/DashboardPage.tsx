import { useQuery } from '@tanstack/react-query';
import { Wrench, ClipboardList, CheckCircle2, AlertTriangle, Package, Clock, Activity, Calendar } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { analyticsApi } from '@/features/analytics/api/analyticsApi';
import { workOrderApi } from '@/features/workorders/api/workOrderApi';
import { equipmentApi } from '@/features/equipment/api/equipmentApi';
import { useAuthStore } from '@/features/auth/stores/authStore';

function StatCard({ icon: Icon, label, value, sub, color }: {
  icon: React.ElementType; label: string; value: any; sub?: string; color: string
}) {
  return (
    <div className="bg-white rounded-xl border border-slate-200 p-5">
      <div className="flex items-start justify-between">
        <div>
          <p className="text-xs text-slate-500 font-medium uppercase tracking-wide">{label}</p>
          <p className="text-3xl font-bold text-slate-800 mt-1">{value ?? 0}</p>
          {sub && <p className="text-xs text-slate-400 mt-0.5">{sub}</p>}
        </div>
        <div className={`w-10 h-10 rounded-xl flex items-center justify-center ${color}`}>
          <Icon size={20} className="text-white" />
        </div>
      </div>
    </div>
  );
}

export function DashboardPage() {
  const { user } = useAuthStore();
  const navigate = useNavigate();

  const { data: dashboard } = useQuery({
    queryKey: ['dashboard'],
    queryFn: () => analyticsApi.getDashboard(),
    retry: 1,
  });

  const { data: woStats } = useQuery({
    queryKey: ['workorder-stats'],
    queryFn: () => workOrderApi.getStats(),
    retry: 1,
  });

  const { data: eqStats } = useQuery({
    queryKey: ['equipment-stats'],
    queryFn: () => equipmentApi.getStats(),
    retry: 1,
  });

  const { data: kpis } = useQuery({
    queryKey: ['analytics-kpis'],
    queryFn: () => analyticsApi.getKPIs(),
    retry: 1,
  });

  // Merge all stats — each service may have different field names
  const d = dashboard ?? {};
  const wo = woStats ?? {};
  const eq = eqStats ?? {};

  const hour = new Date().getHours();
  const greeting = hour < 12 ? 'Good morning' : hour < 17 ? 'Good afternoon' : 'Good evening';

  return (
    <div className="p-6 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-xl font-bold text-slate-800">
          {greeting}, {user?.firstName ?? 'there'} 👋
        </h1>
        <p className="text-sm text-slate-500 mt-0.5">
          {new Date().toLocaleDateString('en-US', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })}
        </p>
      </div>

      {/* Equipment stats */}
      <div>
        <h2 className="text-sm font-semibold text-slate-500 uppercase tracking-wide mb-3">Equipment</h2>
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
          <StatCard icon={Wrench}        label="Total Equipment" value={(d as any)?.totalEquipment ?? (eq as any)?.total}      color="bg-blue-500" />
          <StatCard icon={Activity}      label="Active"          value={(d as any)?.activeEquipment ?? (eq as any)?.active}    color="bg-emerald-500" />
          <StatCard icon={AlertTriangle} label="In Maintenance"  value={(d as any)?.underMaintenance ?? (eq as any)?.maintenance} color="bg-amber-500" />
          <StatCard icon={Clock}         label="Retired"         value={(eq as any)?.retired ?? 0}                              color="bg-slate-400" />
        </div>
      </div>

      {/* Work order stats */}
      <div>
        <h2 className="text-sm font-semibold text-slate-500 uppercase tracking-wide mb-3">Work Orders</h2>
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
          <StatCard icon={ClipboardList} label="Total"     value={(d as any)?.totalWorkOrders ?? (wo as any)?.total}     color="bg-purple-500" />
          <StatCard icon={Clock}         label="Pending"   value={(d as any)?.pendingWorkOrders ?? (wo as any)?.pending}  color="bg-slate-500" />
          <StatCard icon={Activity}      label="In Progress" value={(d as any)?.inProgressWorkOrders ?? (wo as any)?.inProgress} color="bg-blue-500" />
          <StatCard icon={CheckCircle2}  label="Completed" value={(d as any)?.completedWorkOrders ?? (wo as any)?.completed} color="bg-teal-500" />
        </div>
      </div>

      {/* KPIs row */}
      {kpis && Object.keys(kpis).length > 0 && (
        <div>
          <h2 className="text-sm font-semibold text-slate-500 uppercase tracking-wide mb-3">Maintenance KPIs</h2>
          <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
            {Object.entries(kpis).slice(0, 4).map(([key, val]) => (
              <div key={key} className="bg-white rounded-xl border border-slate-200 p-5">
                <p className="text-xs text-slate-500 font-medium uppercase tracking-wide">{key.replace(/([A-Z])/g, ' $1').trim()}</p>
                <p className="text-2xl font-bold text-slate-800 mt-1">{String(val)}</p>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Quick Actions */}
      <div>
        <h2 className="text-sm font-semibold text-slate-500 uppercase tracking-wide mb-3">Quick Actions</h2>
        <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
          {[
            { label: 'New Work Order', icon: ClipboardList, to: '/workorders', color: 'text-blue-600 bg-blue-50 hover:bg-blue-100' },
            { label: 'Add Equipment',  icon: Wrench,        to: '/equipment',  color: 'text-emerald-600 bg-emerald-50 hover:bg-emerald-100' },
            { label: 'Add Part',       icon: Package,       to: '/inventory',  color: 'text-amber-600 bg-amber-50 hover:bg-amber-100' },
            { label: 'New Schedule',   icon: Calendar,      to: '/planning',   color: 'text-purple-600 bg-purple-50 hover:bg-purple-100' },
          ].map(({ label, icon: Icon, to, color }) => (
            <button key={to}
              onClick={() => navigate(to, { state: { openCreate: true } })}
              className={`flex items-center gap-3 p-4 rounded-xl border border-transparent transition-colors cursor-pointer ${color}`}>
              <Icon size={20} />
              <span className="text-sm font-medium">{label}</span>
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}
