import { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus, Search, Pencil, Trash2, X, AlertTriangle, ArrowUpDown } from 'lucide-react';
import { inventoryApi } from '@/features/inventory/api/inventoryApi';

function PartModal({ part, onClose }: { part?: any; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!part;
  const [form, setForm] = useState({
    name:             part?.name ?? '',
    partNumber:       part?.partNumber ?? '',
    description:      part?.description ?? '',
    quantityInStock:   part?.quantityInStock?.toString() ?? '0',
    minimumStockLevel: part?.minimumStockLevel?.toString() ?? '0',
    reorderLevel:      part?.reorderLevel?.toString() ?? '0',
    unitPrice:         part?.unitPrice?.toString() ?? '',
    location:          part?.location ?? '',
    category:         part?.category ?? '',
  });
  const set = (k: string, v: string) => setForm(f => ({ ...f, [k]: v }));

  const save = useMutation({
    mutationFn: () => {
      if (!form.partNumber) throw new Error('Part number is required');
      const minStock = parseInt(form.minimumStockLevel) || 0;
      const reorder  = parseInt(form.reorderLevel) || 0;
      const payload = {
        name:              form.name,
        partNumber:        form.partNumber,
        description:       form.description || undefined,
        quantityInStock:   parseInt(form.quantityInStock) || 0,
        minimumStockLevel: minStock,
        reorderLevel:      Math.max(reorder, minStock), // must be >= minimumStockLevel
        unitPrice:         form.unitPrice ? parseFloat(form.unitPrice) : 0,
        location:          form.location || undefined,
        category:          form.category || undefined,
      };
      return isEdit ? inventoryApi.updatePart(part.id, payload) : inventoryApi.createPart(payload);
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['inventory'] }); onClose(); },
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Spare Part' : 'Add Spare Part'}</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Name <span className="text-red-500">*</span></label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.name} onChange={e => set('name', e.target.value)} placeholder="Hydraulic Filter HF-200" />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Part Number</label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.partNumber} onChange={e => set('partNumber', e.target.value)} placeholder="HF-200-OEM" />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Category</label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.category} onChange={e => set('category', e.target.value)} placeholder="Filters, Bearings..." />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Stock Qty</label>
              <input type="number" min="0" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.quantityInStock} onChange={e => set('quantityInStock', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Min Stock</label>
              <input type="number" min="0" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.minimumStockLevel} onChange={e => set('minimumStockLevel', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Reorder Level</label>
              <input type="number" min="0" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.reorderLevel} onChange={e => set('reorderLevel', e.target.value)} />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Unit Price (€)</label>
              <input type="number" min="0" step="0.01" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.unitPrice} onChange={e => set('unitPrice', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Location</label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.location} onChange={e => set('location', e.target.value)} placeholder="Shelf A-3" />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Description</label>
            <textarea rows={2} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              value={form.description} onChange={e => set('description', e.target.value)} />
          </div>

          {save.isError && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={14} /> Failed to save.</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => save.mutate()} disabled={!form.name || !form.partNumber || save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Add Part'}
          </button>
        </div>
      </div>
    </div>
  );
}

function AdjustStockModal({ part, onClose }: { part: any; onClose: () => void }) {
  const qc = useQueryClient();
  const [qty, setQty] = useState('');
  const [reason, setReason] = useState('');
  const [type, setType] = useState<'In' | 'Out' | 'Adjustment'>('In');

  const adjust = useMutation({
    mutationFn: () => {
      // Positive = add stock, Negative = remove stock
      const adjustmentQuantity = type === 'Out' ? -Math.abs(parseInt(qty)) : Math.abs(parseInt(qty));
      return inventoryApi.adjustStock(part.id, adjustmentQuantity, reason);
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['inventory'] }); onClose(); },
  });

  const stock = part.quantityInStock ?? part.quantity ?? 0;

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-sm">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">Adjust Stock</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <p className="text-sm text-slate-600">
            <span className="font-medium">{part.name}</span>
            <span className="text-slate-400 ml-2">Current: {stock} {part.unit ?? 'pcs'}</span>
          </p>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-2">Movement Type</label>
            <div className="flex gap-2">
              {(['In', 'Out', 'Adjustment'] as const).map(t => (
                <button key={t} onClick={() => setType(t)}
                  className={`flex-1 py-2 rounded-lg text-xs font-medium border transition-colors ${
                    type === t ? 'bg-blue-600 text-white border-blue-600' : 'border-slate-200 text-slate-600 hover:bg-slate-50'
                  }`}>
                  {t}
                </button>
              ))}
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Quantity <span className="text-red-500">*</span></label>
            <input type="number" min="1"
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={qty} onChange={e => setQty(e.target.value)} placeholder="10" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Reason <span className="text-red-500">*</span></label>
            <input
              className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={reason} onChange={e => setReason(e.target.value)} placeholder="Purchase Order #PO-2026-042" />
          </div>
          {adjust.isError && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={14} /> Failed.</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => adjust.mutate()} disabled={!qty || !reason || adjust.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {adjust.isPending ? 'Saving...' : 'Confirm'}
          </button>
        </div>
      </div>
    </div>
  );
}

export function InventoryPage() {
  const qc = useQueryClient();
  const [search, setSearch] = useState('');
  const [modal, setModal] = useState<{ type: 'form' | 'stock'; part?: any } | null>(null);
  const location = useLocation();
  useEffect(() => { if (location.state?.openCreate) setModal({ type: 'form' }); }, []);

  // No pagination — backend returns all at once
  const { data, isLoading } = useQuery({
    queryKey: ['inventory', { search }],
    queryFn: () => inventoryApi.getParts({ search: search || undefined }),
  });

  const del = useMutation({
    mutationFn: (id: string) => inventoryApi.deletePart(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['inventory'] }),
  });

  // Backend returns { totalCount, spareParts }
  const items: any[] = (data as any)?.spareParts ?? (data as any)?.items ?? [];
  const total: number = (data as any)?.totalCount ?? items.length;

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Inventory</h1>
          <p className="text-sm text-slate-500">{total} spare parts</p>
        </div>
        <button onClick={() => setModal({ type: 'form' })}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
          <Plus size={16} /> Add Part
        </button>
      </div>

      <div className="relative max-w-md">
        <Search size={15} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
        <input
          className="w-full pl-9 pr-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="Search by name, part number..." value={search}
          onChange={e => setSearch(e.target.value)} />
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 border-b border-slate-200">
            <tr>
              {['Name', 'Part No.', 'Category', 'Stock', 'Min', 'Unit Price', 'Location', ''].map(h => (
                <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {isLoading ? Array.from({ length: 5 }).map((_, i) => (
              <tr key={i}>{Array.from({ length: 8 }).map((_, j) => (
                <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
              ))}</tr>
            )) : items.length === 0 ? (
              <tr><td colSpan={8} className="px-4 py-16 text-center">
                <div className="flex flex-col items-center gap-2 text-slate-400">
                  <Search size={24} />
                  <p className="font-medium">No parts found</p>
                  <p className="text-xs">Add your first spare part to get started.</p>
                </div>
              </td></tr>
            ) : items.map((part: any) => {
              const stock = part.quantityInStock ?? part.quantity ?? 0;
              const minStock = part.minimumStockLevel ?? part.minQuantity ?? 0;
              const isLow = stock <= minStock;
              return (
                <tr key={part.id} className="hover:bg-slate-50">
                  <td className="px-4 py-3 font-medium text-slate-800">{part.name}</td>
                  <td className="px-4 py-3 text-slate-500 font-mono text-xs">{part.partNumber || '—'}</td>
                  <td className="px-4 py-3 text-slate-500 text-xs">{part.category || '—'}</td>
                  <td className="px-4 py-3">
                    <span className={`font-semibold ${isLow ? 'text-red-600' : 'text-slate-800'}`}>{stock}</span>
                    {isLow && <span className="ml-1.5 text-xs bg-red-100 text-red-600 px-1.5 py-0.5 rounded-full">Low</span>}
                  </td>
                  <td className="px-4 py-3 text-slate-500">{minStock}</td>
                  <td className="px-4 py-3 text-slate-500">{part.unitPrice != null ? `€${Number(part.unitPrice).toFixed(2)}` : '—'}</td>
                  <td className="px-4 py-3 text-slate-500 text-xs">{part.location || '—'}</td>
                  <td className="px-4 py-3">
                    <div className="flex items-center gap-1">
                      <button onClick={() => setModal({ type: 'stock', part })} title="Adjust stock"
                        className="p-1.5 text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 rounded-lg">
                        <ArrowUpDown size={14} />
                      </button>
                      <button onClick={() => setModal({ type: 'form', part })}
                        className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                        <Pencil size={14} />
                      </button>
                      <button onClick={() => { if (confirm(`Delete "${part.name}"?`)) del.mutate(part.id); }}
                        className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg">
                        <Trash2 size={14} />
                      </button>
                    </div>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>

      {modal?.type === 'form'  && <PartModal part={modal.part} onClose={() => setModal(null)} />}
      {modal?.type === 'stock' && modal.part && <AdjustStockModal part={modal.part} onClose={() => setModal(null)} />}
    </div>
  );
}
