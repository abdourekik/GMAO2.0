import { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus, Search, Pencil, Trash2, X, AlertTriangle, Play, Power, PowerOff } from 'lucide-react';
import { planningApi } from '@/features/planning/api/planningApi';
import { equipmentApi } from '@/features/equipment/api/equipmentApi';

const FREQUENCIES = ['Daily', 'Weekly', 'Monthly', 'Quarterly', 'Yearly'];

const STATUS_COLOR: Record<string, string> = {
  Active:   'bg-emerald-100 text-emerald-700',
  Inactive: 'bg-slate-100 text-slate-500',
  Draft:    'bg-amber-100 text-amber-700',
};

function ScheduleModal({ schedule, onClose }: { schedule?: any; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!schedule;
  const [form, setForm] = useState({
    title:             schedule?.title ?? '',
    description:       schedule?.description ?? '',
    equipmentId:       schedule?.equipmentId ?? '',
    frequency:         schedule?.frequency ?? 'Monthly',
    intervalDays:      schedule?.intervalDays?.toString() ?? '30',
    nextExecutionDate: schedule?.nextExecutionDate?.split('T')[0] ?? '',
    estimatedDuration: schedule?.estimatedDuration?.toString() ?? '',
    assignedToId:      schedule?.assignedToId ?? '',
    notes:             schedule?.notes ?? '',
  });
  const set = (k: string, v: string) => setForm(f => ({ ...f, [k]: v }));


  const { data: eqData } = useQuery({
    queryKey: ["equipment-all"],
    queryFn: () => equipmentApi.getAll({ pageSize: 200 }),
  });
  const equipmentList: any[] = eqData?.equipments ?? eqData?.items ?? [];

  const save = useMutation({
    mutationFn: () => {
      const payload = {
        ...form,
        intervalDays:      form.intervalDays ? parseInt(form.intervalDays) : undefined,
        estimatedDuration: form.estimatedDuration ? parseFloat(form.estimatedDuration) : undefined,
        nextExecutionDate: form.nextExecutionDate || undefined,
        equipmentId:       form.equipmentId || undefined,
        assignedToId:      form.assignedToId || undefined,
        notes:             form.notes || undefined,
        description:       form.description || undefined,
      };
      return isEdit ? planningApi.update(schedule.id, payload) : planningApi.create(payload);
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['planning'] }); onClose(); },
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Schedule' : 'New Maintenance Schedule'}</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Title <span className="text-red-500">*</span></label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.title} onChange={e => set('title', e.target.value)} placeholder="Monthly oil change — Compressor AC-01" />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Frequency</label>
              <select className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.frequency} onChange={e => set('frequency', e.target.value)}>
                {FREQUENCIES.map(f => <option key={f} value={f}>{f}</option>)}
              </select>
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Interval (days)</label>
              <input type="number" min="1" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.intervalDays} onChange={e => set('intervalDays', e.target.value)} placeholder="30" />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Next Execution</label>
              <input type="date" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.nextExecutionDate} onChange={e => set('nextExecutionDate', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Est. Duration (hrs)</label>
              <input type="number" min="0" step="0.5" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.estimatedDuration} onChange={e => set('estimatedDuration', e.target.value)} placeholder="2" />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Equipment</label>
            <select className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.equipmentId} onChange={e => set('equipmentId', e.target.value)}>
              <option value="">— Select equipment (optional) —</option>
              {equipmentList.map((eq: any) => (
                <option key={eq.id} value={eq.id}>
                  {eq.name}{eq.serialNumber ? ` — ${eq.serialNumber}` : ''}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Description</label>
            <textarea rows={2} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={form.description} onChange={e => set('description', e.target.value)} />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Notes</label>
            <textarea rows={2} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={form.notes} onChange={e => set('notes', e.target.value)} />
          </div>
          {save.isError && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={14} /> Failed to save.</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => save.mutate()} disabled={!form.title || save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Create Schedule'}
          </button>
        </div>
      </div>
    </div>
  );
}

export function PlanningPage() {
  const qc = useQueryClient();
  const [statusFilter, setStatusFilter] = useState('');
  const [page, setPage] = useState(1);
  const [modal, setModal] = useState<{ schedule?: any } | null>(null);
  const location = useLocation();
  useEffect(() => { if (location.state?.openCreate) setModal({}); }, []);

  const { data, isLoading } = useQuery({
    queryKey: ['planning', { statusFilter, page }],
    queryFn: () => planningApi.getAll({ status: statusFilter || undefined, page, pageSize: 10 }),
  });

  const { data: stats } = useQuery({
    queryKey: ['planning-stats'],
    queryFn: () => planningApi.getStats(),
    retry: 1,
  });

  const del = useMutation({
    mutationFn: (id: string) => planningApi.delete(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['planning'] }),
  });

  const activate = useMutation({
    mutationFn: (id: string) => planningApi.activate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['planning'] }),
  });

  const deactivate = useMutation({
    mutationFn: (id: string) => planningApi.deactivate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['planning'] }),
  });

  const execute = useMutation({
    mutationFn: (id: string) => planningApi.execute(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['planning'] }),
  });

  // Backend may return { schedules, totalCount } or { items, totalCount }
  const items: any[] = (data as any)?.schedules ?? (data as any)?.items ?? [];
  const total: number = (data as any)?.totalCount ?? 0;
  const totalPages = Math.ceil(total / 10) || 1;

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Planning</h1>
          <p className="text-sm text-slate-500">{total} maintenance schedules</p>
        </div>
        <button onClick={() => setModal({})}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
          <Plus size={16} /> New Schedule
        </button>
      </div>

      {/* Stats */}
      {stats && (
        <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
          {Object.entries(stats).filter(([k]) => !k.toLowerCase().includes('id')).slice(0, 4).map(([key, val]) => (
            <div key={key} className="bg-white rounded-xl border border-slate-200 p-4">
              <p className="text-2xl font-bold text-slate-800">{String(val)}</p>
              <p className="text-xs text-slate-500 capitalize mt-0.5">{key.replace(/([A-Z])/g, ' $1').trim()}</p>
            </div>
          ))}
        </div>
      )}

      <div className="flex gap-3">
        <select className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          value={statusFilter} onChange={e => { setStatusFilter(e.target.value); setPage(1); }}>
          <option value="">All statuses</option>
          <option value="Active">Active</option>
          <option value="Inactive">Inactive</option>
          <option value="Draft">Draft</option>
        </select>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 border-b border-slate-200">
            <tr>
              {['Title', 'Frequency', 'Next Execution', 'Status', ''].map(h => (
                <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {isLoading ? Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>{Array.from({ length: 5 }).map((_, j) => (
                <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
              ))}</tr>
            )) : items.length === 0 ? (
              <tr><td colSpan={5} className="px-4 py-16 text-center">
                <div className="flex flex-col items-center gap-2 text-slate-400">
                  <Search size={24} /><p className="font-medium">No schedules found</p>
                  <p className="text-xs">Create your first maintenance schedule.</p>
                </div>
              </td></tr>
            ) : items.map(s => (
              <tr key={s.id} className="hover:bg-slate-50">
                <td className="px-4 py-3 font-medium text-slate-800 max-w-[220px] truncate">{s.title}</td>
                <td className="px-4 py-3 text-slate-500 text-xs">{s.frequency}{s.intervalDays ? ` (${s.intervalDays}d)` : ''}</td>
                <td className="px-4 py-3 text-slate-500 text-xs">
                  {s.nextExecutionDate ? new Date(s.nextExecutionDate).toLocaleDateString() : '—'}
                </td>
                <td className="px-4 py-3">
                  <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${STATUS_COLOR[s.status] ?? 'bg-slate-100 text-slate-600'}`}>
                    {s.status}
                  </span>
                </td>
                <td className="px-4 py-3">
                  <div className="flex items-center gap-1">
                    <button onClick={() => execute.mutate(s.id)} title="Execute now"
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg" disabled={execute.isPending}>
                      <Play size={14} />
                    </button>
                    {s.status !== 'Active'
                      ? <button onClick={() => activate.mutate(s.id)} title="Activate"
                          className="p-1.5 text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 rounded-lg">
                          <Power size={14} />
                        </button>
                      : <button onClick={() => deactivate.mutate(s.id)} title="Deactivate"
                          className="p-1.5 text-slate-400 hover:text-amber-600 hover:bg-amber-50 rounded-lg">
                          <PowerOff size={14} />
                        </button>
                    }
                    <button onClick={() => setModal({ schedule: s })}
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                      <Pencil size={14} />
                    </button>
                    <button onClick={() => { if (confirm(`Delete "${s.title}"?`)) del.mutate(s.id); }}
                      className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg">
                      <Trash2 size={14} />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {totalPages > 1 && (
          <div className="flex items-center justify-between px-4 py-3 border-t border-slate-100">
            <p className="text-xs text-slate-500">Page {page} of {totalPages}</p>
            <div className="flex gap-2">
              <button disabled={page === 1} onClick={() => setPage(p => p - 1)}
                className="px-3 py-1.5 text-xs border border-slate-200 rounded-lg disabled:opacity-40 hover:bg-slate-50">Previous</button>
              <button disabled={page === totalPages} onClick={() => setPage(p => p + 1)}
                className="px-3 py-1.5 text-xs border border-slate-200 rounded-lg disabled:opacity-40 hover:bg-slate-50">Next</button>
            </div>
          </div>
        )}
      </div>

      {modal !== null && <ScheduleModal schedule={modal.schedule} onClose={() => setModal(null)} />}
    </div>
  );
}
