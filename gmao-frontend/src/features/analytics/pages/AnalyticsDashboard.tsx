import { useState, useEffect } from 'react';
import {
  LineChart, Line, BarChart, Bar, PieChart, Pie, Cell,
  XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer,
} from 'recharts';
import { Activity, AlertTriangle, CheckCircle, Package, Wrench, TrendingUp, Clock, BarChart2 } from 'lucide-react';
import { analyticsApi } from '../api/analyticsApi';

type Tab = 'overview' | 'equipment' | 'workorders' | 'inventory';

const KpiCard = ({ title, value, subtitle, icon, color }: {
  title: string; value: string | number; subtitle?: string;
  icon: React.ReactNode; color: string;
}) => (
  <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
    <div className="flex items-center justify-between">
      <div>
        <p className="text-sm text-gray-500">{title}</p>
        <p className="text-3xl font-bold mt-1" style={{ color }}>{value}</p>
        {subtitle && <p className="text-xs text-gray-400 mt-1">{subtitle}</p>}
      </div>
      <div className="p-3 rounded-full" style={{ backgroundColor: color + '20' }}>{icon}</div>
    </div>
  </div>
);

const PRIORITY_COLORS: Record<string, string> = {
  Low: '#10b981', Medium: '#f59e0b', High: '#f97316', Critical: '#ef4444',
};
const TYPE_COLORS: Record<string, string> = {
  Preventive: '#10b981', Corrective: '#ef4444', Emergency: '#f97316',
};
const STATUS_COLORS = ['#f59e0b', '#3b82f6', '#8b5cf6', '#10b981', '#6b7280'];
const EQ_STATUS_COLORS = ['#10b981', '#f59e0b', '#6b7280', '#ef4444'];
const STOCK_COLORS = ['#10b981', '#f59e0b', '#ef4444'];

export default function AnalyticsDashboard() {
  const [activeTab, setActiveTab] = useState<Tab>('overview');
  const [equipment, setEquipment] = useState<any>(null);
  const [workOrders, setWorkOrders] = useState<any>(null);
  const [inventory, setInventory] = useState<any>(null);
  const [kpis, setKpis] = useState<any>(null);
  const [trends, setTrends] = useState<any>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchAll = async () => {
    setLoading(true);
    setError(null);
    try {
      const [eq, wo, inv, kp, tr] = await Promise.all([
        analyticsApi.getEquipmentAnalytics(),
        analyticsApi.getWorkOrderAnalytics(),
        analyticsApi.getInventoryAnalytics(),
        analyticsApi.getKPIs(),
        analyticsApi.getTrends(),
      ]);
      setEquipment(eq);
      setWorkOrders(wo);
      setInventory(inv);
      setKpis(kp);
      setTrends(tr);
    } catch (err: any) {
      setError(err?.message || 'Failed to load analytics data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchAll(); }, []);

  const tabs: { id: Tab; label: string }[] = [
    { id: 'overview',   label: 'Overview' },
    { id: 'equipment',  label: 'Equipment' },
    { id: 'workorders', label: 'Work Orders' },
    { id: 'inventory',  label: 'Inventory' },
  ];

  if (loading) return (
    <div className="p-8 flex items-center justify-center h-64">
      <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      <p className="ml-4 text-gray-500">Loading analytics...</p>
    </div>
  );

  if (error) return (
    <div className="p-8">
      <div className="bg-red-50 border border-red-200 rounded-xl p-6">
        <p className="text-red-700 font-medium">{error}</p>
        <button onClick={fetchAll} className="mt-3 px-4 py-2 bg-red-600 text-white rounded-lg text-sm hover:bg-red-700">
          Retry
        </button>
      </div>
    </div>
  );

  const sysHealthVal = Math.round(kpis?.overallSystemHealth ?? 0);
  const sysHealthColor = sysHealthVal > 80 ? '#10b981' : sysHealthVal > 60 ? '#f59e0b' : '#ef4444';
  const preventivePct = Math.round(kpis?.preventivePercentage ?? 0);
  const criticalAlerts = (workOrders?.overdueWorkOrders ?? 0) + (kpis?.criticalEquipmentCount ?? 0);

  const eqStatusData = [
    { name: 'Active',      value: equipment?.activeEquipment      ?? 0 },
    { name: 'Maintenance', value: equipment?.maintenanceEquipment  ?? 0 },
    { name: 'Inactive',    value: equipment?.inactiveEquipment     ?? 0 },
    { name: 'Retired',     value: equipment?.retiredEquipment      ?? 0 },
  ];

  const woStatusData = [
    { name: 'Open',       value: workOrders?.openWorkOrders       ?? 0 },
    { name: 'Assigned',   value: workOrders?.assignedWorkOrders   ?? 0 },
    { name: 'InProgress', value: workOrders?.inProgressWorkOrders ?? 0 },
    { name: 'Completed',  value: workOrders?.completedWorkOrders  ?? 0 },
    { name: 'Cancelled',  value: workOrders?.cancelledWorkOrders  ?? 0 },
  ];

  const stockHealthData = [
    { name: 'Healthy',      value: Math.max(0, (inventory?.totalSpareParts ?? 0) - (inventory?.lowStockParts ?? 0) - (inventory?.outOfStockParts ?? 0)) },
    { name: 'Low Stock',    value: inventory?.lowStockParts   ?? 0 },
    { name: 'Out of Stock', value: inventory?.outOfStockParts ?? 0 },
  ];

  return (
    <div className="p-8 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Analytics Dashboard</h1>
        <p className="text-gray-500 text-sm mt-1">Real-time maintenance performance metrics</p>
      </div>

      {/* Tabs */}
      <div className="flex gap-2 bg-gray-100 p-1 rounded-xl w-fit">
        {tabs.map(tab => (
          <button
            key={tab.id}
            onClick={() => setActiveTab(tab.id)}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
              activeTab === tab.id
                ? 'bg-blue-600 text-white shadow-sm'
                : 'text-gray-500 hover:text-gray-700'
            }`}
          >
            {tab.label}
          </button>
        ))}
      </div>

      {/* ─────────────── OVERVIEW TAB ─────────────── */}
      {activeTab === 'overview' && (
        <div className="space-y-6">
          {/* KPI Row */}
          <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
            <KpiCard title="System Health"          value={sysHealthVal + '%'}                          color={sysHealthColor}  icon={<Activity size={22} style={{ color: sysHealthColor }} />} subtitle="Overall performance score" />
            <KpiCard title="Equipment Availability"  value={Math.round(kpis?.equipmentAvailability ?? 0) + '%'} color="#3b82f6" icon={<Wrench size={22} color="#3b82f6" />}   subtitle="Non-maintenance equipment" />
            <KpiCard title="Completion Rate"         value={Math.round(Number(workOrders?.completionRate ?? 0)) + '%'}  color="#8b5cf6" icon={<CheckCircle size={22} color="#8b5cf6" />} subtitle="Work orders completed" />
            <KpiCard title="Stock Health"            value={Math.round(inventory?.stockHealthPercentage ?? 0) + '%'}    color="#0d9488" icon={<Package size={22} color="#0d9488" />}  subtitle="Parts at or above minimum" />
          </div>

          {/* Trend Charts */}
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Work Order Trends (6 months)</h3>
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <LineChart data={trends?.workOrders ?? []}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Legend />
                    <Line type="monotone" dataKey="created"   stroke="#3b82f6" name="Created"   dot strokeWidth={2} />
                    <Line type="monotone" dataKey="completed" stroke="#10b981" name="Completed" dot strokeWidth={2} />
                  </LineChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Equipment Maintenance Activity (6 months)</h3>
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={trends?.equipmentMaintenance ?? []}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Bar dataKey="count" fill="#f59e0b" name="Maintenance" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>
          </div>

          {/* Stat Cards */}
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <div className="flex items-center gap-3 mb-2">
                <AlertTriangle size={20} className="text-orange-500" />
                <h3 className="text-sm font-semibold text-gray-700">Critical Alerts</h3>
              </div>
              {criticalAlerts > 0 ? (
                <div className="flex items-center gap-3">
                  <span className="text-4xl font-bold text-red-600">{criticalAlerts}</span>
                  <div className="text-sm text-gray-500">
                    <p>{workOrders?.overdueWorkOrders ?? 0} overdue work orders</p>
                    <p>{kpis?.criticalEquipmentCount ?? 0} critical equipment alerts</p>
                  </div>
                </div>
              ) : (
                <div className="flex items-center gap-2 text-green-600">
                  <CheckCircle size={20} />
                  <span className="font-medium">No critical alerts</span>
                </div>
              )}
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <div className="flex items-center gap-3 mb-3">
                <TrendingUp size={20} className="text-blue-500" />
                <h3 className="text-sm font-semibold text-gray-700">Preventive vs Corrective Maintenance</h3>
              </div>
              <div className="w-full bg-gray-200 rounded-full h-4 mb-2">
                <div className="bg-blue-600 h-4 rounded-full transition-all" style={{ width: `${preventivePct}%` }} />
              </div>
              <div className="flex justify-between text-xs text-gray-500">
                <span>Preventive {preventivePct}%</span>
                <span>Corrective {100 - preventivePct}%</span>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* ─────────────── EQUIPMENT TAB ─────────────── */}
      {activeTab === 'equipment' && (
        <div className="space-y-6">
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <KpiCard title="Total Equipment" value={equipment?.totalEquipment ?? 0} color="#3b82f6" icon={<Wrench size={22} color="#3b82f6" />} subtitle={`${equipment?.activeEquipment ?? 0} active`} />
            <KpiCard title="Failure Rate"    value={(equipment?.failureRate ?? 0).toFixed(1) + '%'} color={(equipment?.failureRate ?? 0) > 20 ? '#ef4444' : '#f59e0b'} icon={<AlertTriangle size={22} color={(equipment?.failureRate ?? 0) > 20 ? '#ef4444' : '#f59e0b'} />} subtitle="Equipment with recent maintenance" />
            <KpiCard title="MTBF"           value={(equipment?.mTBF ?? 0).toFixed(0) + ' days'} color="#10b981" icon={<Clock size={22} color="#10b981" />} subtitle="Mean time between failures" />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Equipment by Status</h3>
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie data={eqStatusData} dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={100}>
                      {eqStatusData.map((_, i) => <Cell key={i} fill={EQ_STATUS_COLORS[i]} />)}
                    </Pie>
                    <Tooltip />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Equipment by Category</h3>
              <div className="h-80">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={(equipment?.equipmentByCategory ?? []).map((c: any) => ({ name: c.category, count: c.count }))}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="name" tick={{ fontSize: 10 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Bar dataKey="count" fill="#3b82f6" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Monthly Maintenance Activity</h3>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <LineChart data={equipment?.monthlyTrend ?? []}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Line type="monotone" dataKey="count" stroke="#8b5cf6" name="Maintenance" dot strokeWidth={2} />
                  </LineChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Top Equipment by Work Orders</h3>
              {(equipment?.topByWorkOrders ?? []).length === 0 ? (
                <p className="text-gray-400 text-sm mt-4">No data available</p>
              ) : (
                <div className="space-y-3 mt-2">
                  {(equipment?.topByWorkOrders ?? []).map((item: any, i: number) => {
                    const rankColor = i === 0 ? '#f59e0b' : i === 1 ? '#6b7280' : i === 2 ? '#b45309' : '#d1d5db';
                    return (
                      <div key={i} className="flex items-center gap-3">
                        <span className="w-7 h-7 rounded-full flex items-center justify-center text-xs font-bold text-white" style={{ backgroundColor: rankColor }}>
                          {i + 1}
                        </span>
                        <span className="flex-1 text-sm text-gray-700 truncate">{item.name}</span>
                        <span className="text-sm font-semibold text-gray-800">{item.count}</span>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          </div>
        </div>
      )}

      {/* ─────────────── WORK ORDERS TAB ─────────────── */}
      {activeTab === 'workorders' && (
        <div className="space-y-6">
          <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
            <KpiCard title="Total Work Orders" value={workOrders?.totalWorkOrders ?? 0}                  color="#3b82f6" icon={<BarChart2 size={22} color="#3b82f6" />} />
            <KpiCard title="Open"              value={workOrders?.openWorkOrders ?? 0}                   color="#f59e0b" icon={<Activity size={22} color="#f59e0b" />}   subtitle="Pending assignment" />
            <KpiCard title="Overdue"           value={workOrders?.overdueWorkOrders ?? 0}               color={(workOrders?.overdueWorkOrders ?? 0) > 0 ? '#ef4444' : '#10b981'} icon={<AlertTriangle size={22} color={(workOrders?.overdueWorkOrders ?? 0) > 0 ? '#ef4444' : '#10b981'} />} />
            <KpiCard title="Avg Resolution"    value={(workOrders?.averageCompletionTimeHours ?? 0).toFixed(1) + 'h'} color="#8b5cf6" icon={<Clock size={22} color="#8b5cf6" />} subtitle="Mean time to complete" />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">By Status</h3>
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie data={woStatusData} dataKey="value" nameKey="name" cx="50%" cy="50%" innerRadius={60} outerRadius={90}>
                      {woStatusData.map((_, i) => <Cell key={i} fill={STATUS_COLORS[i]} />)}
                    </Pie>
                    <Tooltip />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">By Priority</h3>
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie data={workOrders?.workOrdersByPriority ?? []} dataKey="count" nameKey="priority" cx="50%" cy="50%" innerRadius={60} outerRadius={90}>
                      {(workOrders?.workOrdersByPriority ?? []).map((entry: any, i: number) => (
                        <Cell key={i} fill={PRIORITY_COLORS[entry.priority] ?? '#6b7280'} />
                      ))}
                    </Pie>
                    <Tooltip formatter={(val: any, _: any, props: any) => [val, props.payload.priority]} />
                    <Legend formatter={(_: any, entry: any) => entry.payload.priority} />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">By Type</h3>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={(workOrders?.workOrdersByType ?? []).map((t: any) => ({ name: t.type, count: t.count }))}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Bar dataKey="count" radius={[4, 4, 0, 0]}>
                      {(workOrders?.workOrdersByType ?? []).map((t: any, i: number) => (
                        <Cell key={i} fill={TYPE_COLORS[t.type] ?? '#3b82f6'} />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Top Equipment by Work Orders</h3>
              {(workOrders?.topEquipmentByWorkOrders ?? []).length === 0 ? (
                <p className="text-gray-400 text-sm mt-4">No data available</p>
              ) : (
                <table className="w-full text-sm">
                  <thead>
                    <tr className="text-left text-gray-500 border-b border-gray-100">
                      <th className="pb-2 font-medium">Equipment</th>
                      <th className="pb-2 font-medium text-right">Work Orders</th>
                    </tr>
                  </thead>
                  <tbody>
                    {(workOrders?.topEquipmentByWorkOrders ?? []).map((item: any, i: number) => (
                      <tr key={i} className="border-b border-gray-50">
                        <td className="py-2 text-gray-700 truncate max-w-[180px]">{item.name}</td>
                        <td className="py-2 text-right font-semibold text-gray-800">{item.count}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
          </div>
        </div>
      )}

      {/* ─────────────── INVENTORY TAB ─────────────── */}
      {activeTab === 'inventory' && (
        <div className="space-y-6">
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <KpiCard title="Total Parts"  value={inventory?.totalSpareParts ?? 0}     color="#3b82f6" icon={<Package size={22} color="#3b82f6" />} subtitle="Spare parts in system" />
            <KpiCard title="Low Stock"    value={inventory?.lowStockParts ?? 0}        color={(inventory?.lowStockParts ?? 0) > 0 ? '#ef4444' : '#10b981'} icon={<AlertTriangle size={22} color={(inventory?.lowStockParts ?? 0) > 0 ? '#ef4444' : '#10b981'} />} subtitle="Below minimum level" />
            <KpiCard title="Total Value"  value={'$' + (inventory?.totalInventoryValue ?? 0).toLocaleString()} color="#10b981" icon={<TrendingUp size={22} color="#10b981" />} subtitle="Inventory value" />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Parts by Category</h3>
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={(inventory?.partsByCategory ?? []).map((c: any) => ({ name: c.category, count: c.count }))}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                    <XAxis dataKey="name" tick={{ fontSize: 10 }} />
                    <YAxis tick={{ fontSize: 11 }} />
                    <Tooltip />
                    <Bar dataKey="count" fill="#6366f1" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-4">Stock Health Distribution</h3>
              <div className="h-72">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie data={stockHealthData} dataKey="value" nameKey="name" cx="50%" cy="50%" innerRadius={60} outerRadius={90}>
                      {stockHealthData.map((_, i) => <Cell key={i} fill={STOCK_COLORS[i]} />)}
                    </Pie>
                    <Tooltip />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </div>
          </div>

          <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
            <h3 className="text-sm font-semibold text-gray-700 mb-4">Low Stock Items</h3>
            {(inventory?.lowStockItems ?? []).length === 0 ? (
              <div className="flex items-center gap-2 text-green-600 py-4">
                <CheckCircle size={18} />
                <span className="text-sm font-medium">All parts are well stocked ✓</span>
              </div>
            ) : (
              <table className="w-full text-sm">
                <thead>
                  <tr className="text-left text-gray-500 border-b border-gray-100">
                    <th className="pb-2 font-medium">Part Name</th>
                    <th className="pb-2 font-medium text-center">Current Stock</th>
                    <th className="pb-2 font-medium text-center">Minimum Required</th>
                    <th className="pb-2 font-medium text-center">Status</th>
                  </tr>
                </thead>
                <tbody>
                  {(inventory?.lowStockItems ?? []).map((item: any, i: number) => (
                    <tr key={i} className="border-b border-gray-50 hover:bg-gray-50">
                      <td className="py-2.5 text-gray-700">{item.name}</td>
                      <td className="py-2.5 text-center font-semibold text-gray-800">{item.currentStock}</td>
                      <td className="py-2.5 text-center text-gray-500">{item.minimumStock}</td>
                      <td className="py-2.5 text-center">
                        {item.currentStock === 0 ? (
                          <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-700">Out of Stock</span>
                        ) : (
                          <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-orange-100 text-orange-700">Low</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
