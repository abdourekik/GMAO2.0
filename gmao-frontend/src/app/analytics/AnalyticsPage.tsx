import { useQuery } from '@tanstack/react-query';
import { Wrench, ClipboardList, CheckCircle2, AlertTriangle, Package, Clock, Activity, TrendingUp } from 'lucide-react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell, Legend } from 'recharts';
import { analyticsApi } from '@/features/analytics/api/analyticsApi';

// DashboardOverview response shape:
// { Equipment: { TotalEquipment, ActiveEquipment, InactiveEquipment, MaintenanceEquipment, RetiredEquipment, EquipmentByCategory[] }
//   WorkOrders: { TotalWorkOrders, OpenWorkOrders, InProgressWorkOrders, CompletedWorkOrders, OverdueWorkOrders, CompletionRate, WorkOrdersByPriority[], WorkOrdersByType[] }
//   Inventory:  { TotalSpareParts, TotalInventoryValue, LowStockParts, OutOfStockParts }
//   KPIs:       { MTBF, MTTR, PreventiveCount, CorrectiveCount, TotalMaintenanceHours }
//   GeneratedAt }

const PIE_COLORS = ['#10b981', '#f59e0b', '#3b82f6', '#ef4444', '#8b5cf6', '#06b6d4'];

function KPICard({ icon: Icon, label, value, sub, color }: {
  icon: React.ElementType; label: string; value: any; sub?: string; color: string
}) {
  return (
    <div className="bg-white rounded-xl border border-slate-200 p-5 flex items-start gap-4">
      <div className={`w-10 h-10 rounded-xl flex items-center justify-center flex-shrink-0 ${color}`}>
        <Icon size={20} className="text-white" />
      </div>
      <div>
        <div className="flex items-end gap-1">
          <span className="text-2xl font-bold text-slate-800">{value ?? 0}</span>
        </div>
        <p className="text-xs text-slate-500 mt-0.5">{label}</p>
        {sub && <p className="text-xs text-slate-400">{sub}</p>}
      </div>
    </div>
  );
}

export function AnalyticsPage() {
  const { data: overview, isLoading } = useQuery({
    queryKey: ['analytics-dashboard'],
    queryFn: () => analyticsApi.getDashboard(),
    retry: 1,
  });

  // Nested response: overview.Equipment, overview.WorkOrders, overview.Inventory, overview.KPIs
  const eq  = (overview as any)?.equipment  ?? (overview as any)?.Equipment  ?? {};
  const wo  = (overview as any)?.workOrders ?? (overview as any)?.WorkOrders ?? {};
  const inv = (overview as any)?.inventory  ?? (overview as any)?.Inventory  ?? {};
  const kpi = (overview as any)?.kPIs       ?? (overview as any)?.KPIs       ?? (overview as any)?.kpis ?? {};

  // Equipment by category for pie chart
  const eqByCategory: any[] = (eq.equipmentByCategory ?? eq.EquipmentByCategory ?? []).map((c: any) => ({
    name:  c.category ?? c.Category ?? c.name,
    value: c.count    ?? c.Count    ?? c.value,
  }));

  // Work orders by type for bar chart
  const woByType: any[] = (wo.workOrdersByType ?? wo.WorkOrdersByType ?? []).map((t: any) => ({
    name:  t.type  ?? t.Type  ?? t.name,
    value: t.count ?? t.Count ?? t.value,
  }));

  // Work orders by priority
  const woByPriority: any[] = (wo.workOrdersByPriority ?? wo.WorkOrdersByPriority ?? []).map((p: any) => ({
    name:  p.priority ?? p.Priority ?? p.name,
    value: p.count    ?? p.Count    ?? p.value,
  }));

  const mttr = kpi.mTTR ?? kpi.MTTR ?? kpi.mttr ?? 0;
  const mtbf = kpi.mTBF ?? kpi.MTBF ?? kpi.mtbf ?? 0;

  return (
    <div className="p-6 space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-800">Analytics</h1>
        <p className="text-sm text-slate-500">Maintenance performance overview</p>
      </div>

      {isLoading ? (
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
          {Array.from({ length: 8 }).map((_, i) => (
            <div key={i} className="h-24 bg-slate-100 rounded-xl animate-pulse" />
          ))}
        </div>
      ) : (
        <>
          {/* Equipment KPIs */}
          <div>
            <h2 className="text-xs font-semibold text-slate-400 uppercase tracking-wide mb-3">Equipment</h2>
            <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
              <KPICard icon={Wrench}        label="Total Equipment"   value={eq.totalEquipment    ?? eq.TotalEquipment}    color="bg-blue-500" />
              <KPICard icon={Activity}      label="Active"            value={eq.activeEquipment   ?? eq.ActiveEquipment}   color="bg-emerald-500" />
              <KPICard icon={AlertTriangle} label="In Maintenance"    value={eq.maintenanceEquipment ?? eq.MaintenanceEquipment} color="bg-amber-500" />
              <KPICard icon={Clock}         label="Inactive/Retired"  value={(eq.inactiveEquipment ?? eq.InactiveEquipment ?? 0) + (eq.retiredEquipment ?? eq.RetiredEquipment ?? 0)} color="bg-slate-400" />
            </div>
          </div>

          {/* Work Order KPIs */}
          <div>
            <h2 className="text-xs font-semibold text-slate-400 uppercase tracking-wide mb-3">Work Orders</h2>
            <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
              <KPICard icon={ClipboardList} label="Total"       value={wo.totalWorkOrders     ?? wo.TotalWorkOrders}     color="bg-purple-500" />
              <KPICard icon={Clock}         label="Open"        value={wo.openWorkOrders      ?? wo.OpenWorkOrders}      color="bg-slate-500" />
              <KPICard icon={Activity}      label="In Progress" value={wo.inProgressWorkOrders ?? wo.InProgressWorkOrders} color="bg-blue-500" />
              <KPICard icon={CheckCircle2}  label="Completed"   value={wo.completedWorkOrders ?? wo.CompletedWorkOrders}  color="bg-teal-500" />
            </div>
          </div>

          {/* Inventory + KPIs row */}
          <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
            <KPICard icon={Package}      label="Total Parts"   value={inv.totalSpareParts ?? inv.TotalSpareParts}  color="bg-orange-500" />
            <KPICard icon={AlertTriangle} label="Low Stock"    value={inv.lowStockParts   ?? inv.LowStockParts}    color="bg-red-500" />
            <KPICard icon={Clock}         label="MTTR (hrs)"   value={typeof mttr === 'number' ? mttr.toFixed(2) : mttr} color="bg-slate-500" />
            <KPICard icon={TrendingUp}    label="MTBF (days)"  value={typeof mtbf === 'number' ? mtbf.toFixed(1) : mtbf} color="bg-indigo-500" />
          </div>

          {/* Charts */}
          <div className="grid grid-cols-1 xl:grid-cols-2 gap-6">
            {/* Work Orders by Type */}
            {woByType.length > 0 && (
              <div className="bg-white rounded-xl border border-slate-200 p-5">
                <h3 className="text-sm font-semibold text-slate-700 mb-4">Work Orders by Type</h3>
                <ResponsiveContainer width="100%" height={220}>
                  <BarChart data={woByType}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f1f5f9" />
                    <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} allowDecimals={false} />
                    <Tooltip />
                    <Bar dataKey="value" fill="#3b82f6" radius={[4,4,0,0]} name="Count" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            )}

            {/* Equipment by Category */}
            {eqByCategory.length > 0 && (
              <div className="bg-white rounded-xl border border-slate-200 p-5">
                <h3 className="text-sm font-semibold text-slate-700 mb-4">Equipment by Category</h3>
                <ResponsiveContainer width="100%" height={220}>
                  <PieChart>
                    <Pie data={eqByCategory} dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={80}>
                      {eqByCategory.map((_: any, i: number) => (
                        <Cell key={i} fill={PIE_COLORS[i % PIE_COLORS.length]} />
                      ))}
                    </Pie>
                    <Tooltip />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            )}

            {/* Work Orders by Priority */}
            {woByPriority.length > 0 && (
              <div className="bg-white rounded-xl border border-slate-200 p-5">
                <h3 className="text-sm font-semibold text-slate-700 mb-4">Work Orders by Priority</h3>
                <ResponsiveContainer width="100%" height={220}>
                  <BarChart data={woByPriority}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f1f5f9" />
                    <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} allowDecimals={false} />
                    <Tooltip />
                    <Bar dataKey="value" radius={[4,4,0,0]} name="Count">
                      {woByPriority.map((entry: any, i: number) => {
                        const colors: Record<string, string> = { Low: '#94a3b8', Medium: '#3b82f6', High: '#f59e0b', Critical: '#ef4444' };
                        return <Cell key={i} fill={colors[entry.name] ?? PIE_COLORS[i]} />;
                      })}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              </div>
            )}

            {/* Completion rate + maintenance hours */}
            <div className="bg-white rounded-xl border border-slate-200 p-5">
              <h3 className="text-sm font-semibold text-slate-700 mb-4">Maintenance Summary</h3>
              <div className="space-y-3">
                {[
                  { label: 'Completion Rate',        value: `${((wo.completionRate ?? wo.CompletionRate ?? 0) * 100).toFixed(1)}%` },
                  { label: 'Overdue Work Orders',    value: wo.overdueWorkOrders ?? wo.OverdueWorkOrders ?? 0 },
                  { label: 'Preventive Orders',      value: kpi.preventiveCount ?? kpi.PreventiveCount ?? 0 },
                  { label: 'Corrective Orders',      value: kpi.correctiveCount ?? kpi.CorrectiveCount ?? 0 },
                  { label: 'Total Maintenance Hrs',  value: kpi.totalMaintenanceHours ?? kpi.TotalMaintenanceHours ?? 0 },
                  { label: 'Out of Stock Parts',     value: inv.outOfStockParts ?? inv.OutOfStockParts ?? 0 },
                  { label: 'Total Inventory Value',  value: `€${Number(inv.totalInventoryValue ?? inv.TotalInventoryValue ?? 0).toFixed(2)}` },
                ].map(({ label, value }) => (
                  <div key={label} className="flex items-center justify-between py-1.5 border-b border-slate-50 last:border-0">
                    <span className="text-sm text-slate-500">{label}</span>
                    <span className="text-sm font-semibold text-slate-800">{String(value)}</span>
                  </div>
                ))}
              </div>
            </div>
          </div>

          {overview && (
            <p className="text-xs text-slate-400 text-right">
              Generated at {new Date((overview as any).generatedAt ?? (overview as any).GeneratedAt).toLocaleString()}
            </p>
          )}
        </>
      )}
    </div>
  );
}
