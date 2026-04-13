import { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus, Search, Pencil, Trash2, X, AlertTriangle, Play, CheckCircle } from 'lucide-react';
import { workOrderApi } from '@/features/workorders/api/workOrderApi';
import { equipmentApi } from '@/features/equipment/api/equipmentApi';

// Exact values from CreateWorkOrderRequestValidator
const TYPES      = ['Corrective', 'Preventive', 'Inspection', 'Emergency'];
const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'];
const STATUSES   = ['', 'Pending', 'InProgress', 'Completed', 'Cancelled'];

const STATUS_COLOR: Record<string, string> = {
  Pending:    'bg-slate-100 text-slate-600',
  InProgress: 'bg-blue-100 text-blue-700',
  Completed:  'bg-emerald-100 text-emerald-700',
  Cancelled:  'bg-red-100 text-red-600',
};
const PRIORITY_COLOR: Record<string, string> = {
  Low:      'bg-slate-100 text-slate-500',
  Medium:   'bg-blue-100 text-blue-600',
  High:     'bg-amber-100 text-amber-700',
  Critical: 'bg-red-100 text-red-700',
};

function WorkOrderModal({ wo, onClose }: { wo?: any; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!wo;
  const today = new Date().toISOString().split('T')[0];

  const [form, setForm] = useState({
    title:              wo?.title ?? '',
    description:        wo?.description ?? '',
    type:               wo?.type ?? 'Corrective',
    priority:           wo?.priority ?? 'Medium',
    equipmentId:        wo?.equipmentId ?? '',
    equipmentName:      wo?.equipmentName ?? '',
    scheduledStartDate: wo?.scheduledStartDate?.split('T')[0] ?? '',
    dueDate:            wo?.dueDate?.split('T')[0] ?? '',
    estimatedHours:     wo?.estimatedHours?.toString() ?? '',
    notes:              wo?.notes ?? '',
  });
  const set = (k: string, v: string) => setForm(f => ({ ...f, [k]: v }));

  const { data: eqData } = useQuery({
    queryKey: ['equipment-all'],
    queryFn: () => equipmentApi.getAll({ pageSize: 200 }),
  });
  const equipmentList: any[] = eqData?.equipments ?? eqData?.items ?? [];

  const handleEquipmentChange = (id: string) => {
    const eq = equipmentList.find((e: any) => e.id === id);
    setForm(f => ({ ...f, equipmentId: id, equipmentName: eq?.name ?? '' }));
  };

  const [errorMsg, setErrorMsg] = useState('');

  const save = useMutation({
    mutationFn: () => {
      const payload: any = {
        title:         form.title,
        type:          form.type,
        priority:      form.priority,
        equipmentId:   form.equipmentId,
        equipmentName: form.equipmentName,
      };
      if (form.description)       payload.description        = form.description;
      if (form.notes)              payload.notes              = form.notes;
      if (form.scheduledStartDate) payload.scheduledStartDate = form.scheduledStartDate;
      if (form.dueDate)            payload.dueDate            = form.dueDate;
      if (form.estimatedHours)     payload.estimatedHours     = parseInt(form.estimatedHours);
      return isEdit ? workOrderApi.update(wo.id, payload) : workOrderApi.create(payload);
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['workorders'] }); onClose(); },
    onError: (err: any) => {
      const errs = err?.response?.data?.errors;
      if (errs) {
        setErrorMsg(Object.values(errs).flat().join(' • '));
      } else {
        setErrorMsg(err?.response?.data?.title ?? err?.message ?? 'Failed to save');
      }
    },
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Work Order' : 'New Work Order'}</h2>
          <button onClick={onClose} className="text-slate-400 hover:text-slate-600"><X size={20} /></button>
        </div>

        <div className="p-5 space-y-4">
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Title <span className="text-red-500">*</span></label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.title} onChange={e => set('title', e.target.value)} placeholder="Replace hydraulic filter" />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Type</label>
              <select className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.type} onChange={e => set('type', e.target.value)}>
                {TYPES.map(t => <option key={t} value={t}>{t}</option>)}
              </select>
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Priority</label>
              <select className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.priority} onChange={e => set('priority', e.target.value)}>
                {PRIORITIES.map(p => <option key={p} value={p}>{p}</option>)}
              </select>
            </div>
          </div>

          {/* Equipment — REQUIRED, sends both id AND name */}
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Equipment <span className="text-red-500">*</span></label>
            <select
              className={`w-full border rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 ${!form.equipmentId ? 'border-red-300' : 'border-slate-200'}`}
              value={form.equipmentId} onChange={e => handleEquipmentChange(e.target.value)}>
              <option value="">— Select equipment —</option>
              {equipmentList.map((eq: any) => (
                <option key={eq.id} value={eq.id}>
                  {eq.name}{eq.serialNumber ? ` — ${eq.serialNumber}` : ''}
                </option>
              ))}
            </select>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Scheduled Start</label>
              <input type="date" min={today}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.scheduledStartDate} onChange={e => set('scheduledStartDate', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Due Date</label>
              <input type="date" min={form.scheduledStartDate || today}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.dueDate} onChange={e => set('dueDate', e.target.value)} />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Estimated Hours</label>
            <input type="number" min="1" max="1000" step="1"
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.estimatedHours} onChange={e => set('estimatedHours', e.target.value)} placeholder="2" />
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

          {errorMsg && (
            <div className="flex items-start gap-2 p-3 bg-red-50 border border-red-100 rounded-lg">
              <AlertTriangle size={14} className="text-red-500 flex-shrink-0 mt-0.5" />
              <p className="text-xs text-red-600">{errorMsg}</p>
            </div>
          )}
        </div>

        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100 text-slate-600">Cancel</button>
          <button onClick={() => { setErrorMsg(''); save.mutate(); }}
            disabled={!form.title || !form.equipmentId || save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Create'}
          </button>
        </div>
      </div>
    </div>
  );
}

function CompleteModal({ wo, onClose }: { wo: any; onClose: () => void }) {
  const qc = useQueryClient();
  const [notes, setNotes] = useState('');
  const [hours, setHours] = useState('');
  const complete = useMutation({
    mutationFn: () => workOrderApi.complete(wo.id, {
      notes: notes || undefined,
      actualDuration: hours ? parseInt(hours) : undefined,
    }),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['workorders'] }); onClose(); },
  });
  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-sm">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">Complete Work Order</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-3">
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Actual Hours</label>
            <input type="number" min="1" step="1"
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={hours} onChange={e => setHours(e.target.value)} placeholder="3" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Completion Notes</label>
            <textarea rows={3} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={notes} onChange={e => setNotes(e.target.value)} placeholder="Work completed successfully..." />
          </div>
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => complete.mutate()} disabled={complete.isPending}
            className="px-4 py-2 text-sm bg-emerald-600 text-white rounded-lg hover:bg-emerald-700 disabled:opacity-50">
            {complete.isPending ? 'Saving...' : 'Mark Complete'}
          </button>
        </div>
      </div>
    </div>
  );
}

export function WorkOrdersPage() {
  const qc = useQueryClient();
  const [status, setStatus] = useState('');
  const [page, setPage] = useState(1);
  const [modal, setModal] = useState<{ type: 'form' | 'complete'; wo?: any } | null>(null);
  const location = useLocation();
  useEffect(() => { if (location.state?.openCreate) setModal({ type: 'form' }); }, []);

  const { data, isLoading } = useQuery({
    queryKey: ['workorders', { status, page }],
    queryFn: () => workOrderApi.getAll({ status: status || undefined, page, pageSize: 10 }),
  });

  const del = useMutation({
    mutationFn: (id: string) => workOrderApi.delete(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['workorders'] }),
  });

  const start = useMutation({
    mutationFn: (id: string) => workOrderApi.start(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['workorders'] }),
  });

  const items: any[] = (data as any)?.workOrders ?? (data as any)?.items ?? [];
  const total: number = (data as any)?.totalCount ?? 0;
  const totalPages = Math.ceil(total / 10) || 1;

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Work Orders</h1>
          <p className="text-sm text-slate-500">{total} total</p>
        </div>
        <button onClick={() => setModal({ type: 'form' })}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
          <Plus size={16} /> New Work Order
        </button>
      </div>

      <div className="flex gap-3">
        <select className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          value={status} onChange={e => { setStatus(e.target.value); setPage(1); }}>
          {STATUSES.map(s => <option key={s} value={s}>{s || 'All statuses'}</option>)}
        </select>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 border-b border-slate-200">
            <tr>
              {['Title', 'Equipment', 'Type', 'Priority', 'Status', 'Scheduled', ''].map(h => (
                <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {isLoading ? Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>{Array.from({ length: 7 }).map((_, j) => (
                <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
              ))}</tr>
            )) : items.length === 0 ? (
              <tr><td colSpan={7} className="px-4 py-16 text-center">
                <div className="flex flex-col items-center gap-2 text-slate-400">
                  <Search size={24} />
                  <p className="font-medium">No work orders found</p>
                  <p className="text-xs">Create your first work order to get started.</p>
                </div>
              </td></tr>
            ) : items.map(wo => (
              <tr key={wo.id} className="hover:bg-slate-50">
                <td className="px-4 py-3 font-medium text-slate-800 max-w-[160px] truncate">{wo.title}</td>
                <td className="px-4 py-3 text-slate-500 text-xs max-w-[130px] truncate">{wo.equipmentName || '—'}</td>
                <td className="px-4 py-3 text-slate-500 text-xs">{wo.type}</td>
                <td className="px-4 py-3">
                  <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${PRIORITY_COLOR[wo.priority] ?? 'bg-slate-100 text-slate-600'}`}>
                    {wo.priority}
                  </span>
                </td>
                <td className="px-4 py-3">
                  <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${STATUS_COLOR[wo.status] ?? 'bg-slate-100 text-slate-600'}`}>
                    {wo.status}
                  </span>
                </td>
                <td className="px-4 py-3 text-slate-500 text-xs">
                  {wo.scheduledStartDate ? new Date(wo.scheduledStartDate).toLocaleDateString() : '—'}
                </td>
                <td className="px-4 py-3">
                  <div className="flex items-center gap-1">
                    {wo.status === 'Pending' && (
                      <button onClick={() => start.mutate(wo.id)} title="Start"
                        className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                        <Play size={14} />
                      </button>
                    )}
                    {wo.status === 'InProgress' && (
                      <button onClick={() => setModal({ type: 'complete', wo })} title="Complete"
                        className="p-1.5 text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 rounded-lg">
                        <CheckCircle size={14} />
                      </button>
                    )}
                    <button onClick={() => setModal({ type: 'form', wo })}
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                      <Pencil size={14} />
                    </button>
                    <button onClick={() => { if (confirm(`Delete "${wo.title}"?`)) del.mutate(wo.id); }}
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

      {modal?.type === 'form'     && <WorkOrderModal wo={modal.wo} onClose={() => setModal(null)} />}
      {modal?.type === 'complete' && modal.wo && <CompleteModal wo={modal.wo} onClose={() => setModal(null)} />}
    </div>
  );
}
