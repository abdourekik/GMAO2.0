import { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus, Search, Pencil, Trash2, X, AlertTriangle } from 'lucide-react';
import { equipmentApi } from '@/features/equipment/api/equipmentApi';
import type { Equipment } from '@/types';

// Status values MUST match backend validator exactly
const STATUSES = ['', 'Active', 'Inactive', 'Maintenance', 'Retired'];

// CreateEquipmentRequest fields (from backend DTO):
// Name*, Description?, SerialNumber?, Model?, Manufacturer?,
// PurchaseDate?, PurchasePrice?, Status*, Location?, Category?, Notes?
// NOTE: No Criticality field in backend DTO
interface EquipmentForm {
  name: string;
  serialNumber: string;
  model: string;
  manufacturer: string;
  category: string;
  location: string;
  status: string;
  purchasePrice: string;
  description: string;
  notes: string;
}

function EquipmentModal({ equipment, onClose }: { equipment?: Equipment; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!equipment;
  const [form, setForm] = useState<EquipmentForm>({
    name:          equipment?.name ?? '',
    serialNumber:  equipment?.serialNumber ?? '',
    model:         equipment?.model ?? '',
    manufacturer:  equipment?.manufacturer ?? '',
    category:      equipment?.category ?? '',
    location:      equipment?.location ?? '',
    status:        equipment?.status ?? 'Active',
    purchasePrice: equipment?.purchasePrice?.toString() ?? '',
    description:   equipment?.description ?? '',
    notes:         equipment?.notes ?? '',
  });

  const set = (k: keyof EquipmentForm, v: string) => setForm(f => ({ ...f, [k]: v }));

  const buildPayload = () => ({
    name:         form.name,
    description:  form.description || undefined,
    serialNumber: form.serialNumber || undefined,
    model:        form.model || undefined,
    manufacturer: form.manufacturer || undefined,
    status:       form.status,
    location:     form.location || undefined,
    category:     form.category || undefined,
    notes:        form.notes || undefined,
    purchasePrice: form.purchasePrice ? parseFloat(form.purchasePrice) : undefined,
    // purchaseDate intentionally omitted — validator rejects future dates
  });

  const save = useMutation({
    mutationFn: () => isEdit
      ? equipmentApi.update(equipment!.id, buildPayload())
      : equipmentApi.create(buildPayload()),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['equipment'] }); onClose(); },
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Equipment' : 'Add Equipment'}</h2>
          <button onClick={onClose} className="text-slate-400 hover:text-slate-600"><X size={20} /></button>
        </div>
        <div className="p-5 space-y-4">
          {/* Name - required */}
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Name <span className="text-red-500">*</span></label>
            <input
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.name}
              onChange={e => set('name', e.target.value)}
              placeholder="Air Compressor AC-01"
            />
          </div>

          {/* Status - required */}
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Status <span className="text-red-500">*</span></label>
            <select
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.status}
              onChange={e => set('status', e.target.value)}
            >
              <option value="Active">Active</option>
              <option value="Inactive">Inactive</option>
              <option value="Maintenance">Maintenance</option>
              <option value="Retired">Retired</option>
            </select>
          </div>

          {/* Optional fields */}
          {[
            { label: 'Serial Number', key: 'serialNumber', placeholder: 'SN-2024-001' },
            { label: 'Model',         key: 'model',        placeholder: 'Atlas Copco GA15' },
            { label: 'Manufacturer',  key: 'manufacturer', placeholder: 'Atlas Copco' },
            { label: 'Category',      key: 'category',     placeholder: 'Compressor, Pump, HVAC...' },
            { label: 'Location',      key: 'location',     placeholder: 'Building A, Floor 2...' },
            { label: 'Purchase Price (€)', key: 'purchasePrice', placeholder: '1500.00' },
          ].map(({ label, key, placeholder }) => (
            <div key={key}>
              <label className="block text-xs font-medium text-slate-600 mb-1">{label}</label>
              <input
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form[key as keyof EquipmentForm]}
                onChange={e => set(key as keyof EquipmentForm, e.target.value)}
                placeholder={placeholder}
                type={key === 'purchasePrice' ? 'number' : 'text'}
                min={key === 'purchasePrice' ? '0' : undefined}
              />
            </div>
          ))}

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Description</label>
            <textarea rows={2}
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={form.description}
              onChange={e => set('description', e.target.value)}
              placeholder="Optional description"
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Notes</label>
            <textarea rows={2}
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={form.notes}
              onChange={e => set('notes', e.target.value)}
              placeholder="Additional notes"
            />
          </div>

          {save.isError && (
            <p className="text-xs text-red-500 flex items-center gap-1">
              <AlertTriangle size={14} /> Failed to save. Check that Name is filled in.
            </p>
          )}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm text-slate-600 border border-slate-200 rounded-lg hover:bg-slate-100 transition-colors">
            Cancel
          </button>
          <button
            onClick={() => save.mutate()}
            disabled={!form.name || save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Add Equipment'}
          </button>
        </div>
      </div>
    </div>
  );
}

const STATUS_COLOR: Record<string, string> = {
  Active:      'bg-emerald-100 text-emerald-700',
  Inactive:    'bg-slate-100 text-slate-500',
  Maintenance: 'bg-amber-100 text-amber-700',
  Retired:     'bg-red-100 text-red-600',
};

export function EquipmentPage() {
  const qc = useQueryClient();
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('');
  const [page, setPage] = useState(1);
  const location = useLocation();
  const [modal, setModal] = useState<{ open: boolean; equipment?: Equipment }>({ open: false });
  useEffect(() => { if (location.state?.openCreate) setModal({ open: true }); }, []);

  const { data, isLoading } = useQuery({
    queryKey: ['equipment', { search, status, page }],
    queryFn: () => equipmentApi.getAll({
      search: search || undefined,
      status: status || undefined,
    }),
  });

  const del = useMutation({
    mutationFn: (id: string) => equipmentApi.delete(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['equipment'] }),
  });

  // Backend returns { totalCount, equipments } not { totalCount, items }
  const items: Equipment[] = (data as any)?.equipments ?? [];
  const total: number = (data as any)?.totalCount ?? 0;

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Equipment</h1>
          <p className="text-sm text-slate-500">{total} total items</p>
        </div>
        <button
          onClick={() => setModal({ open: true })}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium transition-colors"
        >
          <Plus size={16} /> Add Equipment
        </button>
      </div>

      <div className="flex gap-3 flex-wrap">
        <div className="relative flex-1 min-w-[200px]">
          <Search size={15} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
          <input
            className="w-full pl-9 pr-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Search equipment..."
            value={search}
            onChange={e => { setSearch(e.target.value); setPage(1); }}
          />
        </div>
        <select
          className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          value={status}
          onChange={e => { setStatus(e.target.value); setPage(1); }}
        >
          {STATUSES.map(s => <option key={s} value={s}>{s || 'All statuses'}</option>)}
        </select>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 border-b border-slate-200">
            <tr>
              {['Name', 'Serial No.', 'Category', 'Location', 'Status', ''].map(h => (
                <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {isLoading ? (
              Array.from({ length: 5 }).map((_, i) => (
                <tr key={i}>
                  {Array.from({ length: 6 }).map((_, j) => (
                    <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
                  ))}
                </tr>
              ))
            ) : items.length === 0 ? (
              <tr>
                <td colSpan={6} className="px-4 py-16 text-center">
                  <div className="flex flex-col items-center gap-2 text-slate-400">
                    <div className="w-12 h-12 rounded-full bg-slate-100 flex items-center justify-center">
                      <Search size={20} />
                    </div>
                    <p className="font-medium">No equipment found</p>
                    <p className="text-xs">Add your first equipment to get started.</p>
                  </div>
                </td>
              </tr>
            ) : items.map(eq => (
              <tr key={eq.id} className="hover:bg-slate-50 transition-colors">
                <td className="px-4 py-3 font-medium text-slate-800">{eq.name}</td>
                <td className="px-4 py-3 text-slate-500 font-mono text-xs">{eq.serialNumber || '—'}</td>
                <td className="px-4 py-3 text-slate-500">{eq.category || '—'}</td>
                <td className="px-4 py-3 text-slate-500">{eq.location|| '—'}</td>
                <td className="px-4 py-3">
                  <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${STATUS_COLOR[eq.status] ?? 'bg-slate-100 text-slate-600'}`}>
                    {eq.status}
                  </span>
                </td>
                <td className="px-4 py-3">
                  <div className="flex items-center gap-1">
                    <button onClick={() => setModal({ open: true, equipment: eq })}
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors">
                      <Pencil size={15} />
                    </button>
                    <button onClick={() => { if (confirm(`Delete "${eq.name}"?`)) del.mutate(eq.id); }}
                      className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors">
                      <Trash2 size={15} />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {modal.open && <EquipmentModal equipment={modal.equipment} onClose={() => setModal({ open: false })} />}
    </div>
  );
}
