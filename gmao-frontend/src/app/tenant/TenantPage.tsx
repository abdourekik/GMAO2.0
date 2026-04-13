import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Building2, Users, Wrench, ClipboardList, Plus, Pencil, X, AlertTriangle, ChevronLeft, ChevronRight } from 'lucide-react';
import { tenantApi, SUBSCRIPTION_PLANS, TENANT_STATUSES } from '@/features/tenant/api/tenantApi';

function TenantFormModal({ tenant, onClose }: { tenant?: any; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!tenant;
  const [form, setForm] = useState({
    name:          tenant?.name         ?? '',
    displayName:   tenant?.displayName  ?? '',
    contactEmail:  tenant?.contactEmail ?? '',
    contactPhone:  tenant?.contactPhone ?? '',
    contactPerson: tenant?.contactPerson ?? '',
    description:   tenant?.description  ?? '',
    timezone:      tenant?.timezone     ?? '',
    currency:      tenant?.currency     ?? '',
    country:       tenant?.country      ?? '',
    city:          tenant?.city         ?? '',
    subscriptionPlan: String(tenant?.subscriptionPlan ?? 0),
  });
  const set = (k: string, v: string) => setForm(f => ({ ...f, [k]: v }));
  const [errMsg, setErrMsg] = useState('');

  const save = useMutation({
    mutationFn: () => {
      if (!form.name || !form.displayName || !form.contactEmail) throw new Error('Name, display name and email are required');
      if (isEdit) {
        return tenantApi.update(tenant.id, {
          displayName:   form.displayName   || undefined,
          description:   form.description   || undefined,
          contactEmail:  form.contactEmail  || undefined,
          contactPhone:  form.contactPhone  || undefined,
          contactPerson: form.contactPerson || undefined,
          timezone:      form.timezone      || undefined,
          currency:      form.currency      || undefined,
          country:       form.country       || undefined,
          city:          form.city          || undefined,
        });
      }
      return tenantApi.create({
        name:             form.name,
        displayName:      form.displayName,
        contactEmail:     form.contactEmail,
        contactPhone:     form.contactPhone || undefined,
        subscriptionPlan: parseInt(form.subscriptionPlan),
      });
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['tenants'] }); onClose(); },
    onError: (err: any) => {
      const errs = err?.response?.data?.errors;
      setErrMsg(errs
        ? Object.values(errs).flat().join(' • ')
        : err?.response?.data?.message ?? err?.message ?? 'Save failed');
    },
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Tenant' : 'Create Tenant'}</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Name <span className="text-red-500">*</span></label>
              <input disabled={isEdit}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-slate-50 disabled:text-slate-400"
                value={form.name} onChange={e => set('name', e.target.value)} placeholder="acme-corp" />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Display Name <span className="text-red-500">*</span></label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.displayName} onChange={e => set('displayName', e.target.value)} placeholder="Acme Corp" />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Contact Email <span className="text-red-500">*</span></label>
              <input type="email" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.contactEmail} onChange={e => set('contactEmail', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Contact Phone</label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.contactPhone} onChange={e => set('contactPhone', e.target.value)} />
            </div>
          </div>
          {!isEdit && (
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Subscription Plan</label>
              <select value={form.subscriptionPlan} onChange={e => set('subscriptionPlan', e.target.value)}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500">
                {SUBSCRIPTION_PLANS.map(p => <option key={p.value} value={p.value}>{p.label}</option>)}
              </select>
            </div>
          )}
          {isEdit && (
            <>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs font-medium text-slate-600 mb-1">Contact Person</label>
                  <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={form.contactPerson} onChange={e => set('contactPerson', e.target.value)} />
                </div>
                <div>
                  <label className="block text-xs font-medium text-slate-600 mb-1">City</label>
                  <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={form.city} onChange={e => set('city', e.target.value)} />
                </div>
              </div>
              <div className="grid grid-cols-3 gap-3">
                <div>
                  <label className="block text-xs font-medium text-slate-600 mb-1">Country</label>
                  <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={form.country} onChange={e => set('country', e.target.value)} placeholder="FR" />
                </div>
                <div>
                  <label className="block text-xs font-medium text-slate-600 mb-1">Timezone</label>
                  <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={form.timezone} onChange={e => set('timezone', e.target.value)} placeholder="Europe/Paris" />
                </div>
                <div>
                  <label className="block text-xs font-medium text-slate-600 mb-1">Currency</label>
                  <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={form.currency} onChange={e => set('currency', e.target.value)} placeholder="EUR" />
                </div>
              </div>
              <div>
                <label className="block text-xs font-medium text-slate-600 mb-1">Description</label>
                <textarea rows={2} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
                  value={form.description} onChange={e => set('description', e.target.value)} />
              </div>
            </>
          )}
          {errMsg && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={13} /> {errMsg}</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => save.mutate()} disabled={save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Create Tenant'}
          </button>
        </div>
      </div>
    </div>
  );
}

function UsageBar({ current, max, label }: { current: number; max: number; label: string }) {
  const pct = max > 0 ? Math.min(100, (current / max) * 100) : 0;
  const color = pct > 90 ? 'bg-red-500' : pct > 70 ? 'bg-amber-500' : 'bg-emerald-500';
  return (
    <div className="space-y-1">
      <div className="flex justify-between text-xs text-slate-500">
        <span>{label}</span>
        <span>{current} / {max}</span>
      </div>
      <div className="h-1.5 bg-slate-100 rounded-full overflow-hidden">
        <div className={`h-full rounded-full ${color}`} style={{ width: `${pct}%` }} />
      </div>
    </div>
  );
}

function TenantDetailPanel({ tenant, onClose }: { tenant: any; onClose: () => void }) {
  const qc = useQueryClient();
  const { data: usage } = useQuery({
    queryKey: ['tenant-usage', tenant.id],
    queryFn: () => tenantApi.getUsage(tenant.id),
  });

  const changeStatus = useMutation({
    mutationFn: (action: 'activate' | 'suspend') =>
      action === 'activate' ? tenantApi.activate(tenant.id) : tenantApi.suspend(tenant.id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['tenants'] }),
  });

  const statusInfo = TENANT_STATUSES.find(s => s.value === tenant.statusName) ?? { color: 'bg-slate-100 text-slate-600' };
  const planInfo   = SUBSCRIPTION_PLANS.find(p => p.value === tenant.subscriptionPlan);

  return (
    <div className="bg-white border-l border-slate-200 w-80 flex-shrink-0 overflow-y-auto">
      <div className="flex items-center justify-between p-4 border-b">
        <h3 className="font-semibold text-slate-800 text-sm">{tenant.displayName}</h3>
        <button onClick={onClose}><X size={18} className="text-slate-400" /></button>
      </div>
      <div className="p-4 space-y-4">
        <div className="flex gap-2">
          <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-medium ${statusInfo.color}`}>{tenant.statusName}</span>
          <span className="inline-flex px-2 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-700">{planInfo?.label ?? tenant.subscriptionPlanName}</span>
        </div>
        <div className="space-y-2 text-xs">
          {[
            ['Email',   tenant.contactEmail],
            ['Phone',   tenant.contactPhone  || '—'],
            ['Contact', tenant.contactPerson || '—'],
            ['City',    tenant.city          || '—'],
            ['Country', tenant.country       || '—'],
            ['Timezone',tenant.timezone      || '—'],
            ['Currency',tenant.currency      || '—'],
            ['Created', new Date(tenant.createdAt).toLocaleDateString()],
          ].map(([l, v]) => (
            <div key={l as string} className="flex gap-2">
              <span className="text-slate-400 w-16 flex-shrink-0">{l}</span>
              <span className="text-slate-700 font-medium break-all">{v}</span>
            </div>
          ))}
        </div>

        {/* Usage */}
        {usage?.usage && (
          <div className="space-y-2">
            <p className="text-xs font-semibold text-slate-500 uppercase tracking-wide">Usage</p>
            {usage.usage.map((u: any) => (
              <UsageBar key={u.resource} label={u.resource} current={u.current} max={u.max} />
            ))}
          </div>
        )}

        {/* Stats cards */}
        <div className="grid grid-cols-3 gap-2">
          {[
            { icon: Users,         value: tenant.currentUserCount,      label: 'Users' },
            { icon: Wrench,        value: tenant.currentEquipmentCount, label: 'Equipment' },
            { icon: ClipboardList, value: tenant.currentWorkOrderCount, label: 'Work Orders' },
          ].map(({ icon: Icon, value, label }) => (
            <div key={label} className="bg-slate-50 rounded-lg p-2 text-center">
              <Icon size={14} className="mx-auto text-slate-400 mb-1" />
              <p className="text-sm font-bold text-slate-800">{value}</p>
              <p className="text-xs text-slate-400">{label}</p>
            </div>
          ))}
        </div>

        {/* Actions */}
        <div className="space-y-2 pt-2 border-t border-slate-100">
          {tenant.statusName !== 'Active' && (
            <button onClick={() => changeStatus.mutate('activate')} disabled={changeStatus.isPending}
              className="w-full py-2 bg-emerald-600 text-white rounded-lg text-xs font-medium hover:bg-emerald-700 disabled:opacity-50">
              Activate
            </button>
          )}
          {tenant.statusName === 'Active' && (
            <button onClick={() => changeStatus.mutate('suspend')} disabled={changeStatus.isPending}
              className="w-full py-2 bg-amber-500 text-white rounded-lg text-xs font-medium hover:bg-amber-600 disabled:opacity-50">
              Suspend
            </button>
          )}
        </div>
      </div>
    </div>
  );
}

export function TenantPage() {
  const qc = useQueryClient();
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [page, setPage] = useState(1);
  const [modal, setModal] = useState<{ type: 'form'; tenant?: any } | null>(null);
  const [detail, setDetail] = useState<any>(null);
  const PAGE_SIZE = 20;

  const { data, isLoading } = useQuery({
    queryKey: ['tenants', page, search, statusFilter],
    queryFn: () => tenantApi.getTenants({ search: search || undefined, status: statusFilter || undefined, page, pageSize: PAGE_SIZE }),
  });

  const { data: stats } = useQuery({
    queryKey: ['tenant-stats'],
    queryFn: () => tenantApi.getStats(),
  });

  const items: any[] = data?.items ?? [];
  const total: number = data?.total ?? 0;
  const totalPages = Math.ceil(total / PAGE_SIZE);

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Tenants</h1>
          <p className="text-sm text-slate-500">{total} tenants</p>
        </div>
        <button onClick={() => setModal({ type: 'form' })}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
          <Plus size={16} /> Create Tenant
        </button>
      </div>

      {/* Stats */}
      {stats && (
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-3">
          {[
            { label: 'Total Tenants', value: stats.totalTenants ?? 0, color: 'text-blue-600' },
            { label: 'Active',        value: stats.activeTenants ?? 0, color: 'text-emerald-600' },
            { label: 'Trial',         value: stats.trialTenants ?? 0, color: 'text-amber-600' },
            { label: 'Suspended',     value: stats.suspendedTenants ?? 0, color: 'text-red-600' },
          ].map(({ label, value, color }) => (
            <div key={label} className="bg-white rounded-xl border border-slate-200 p-4">
              <p className={`text-2xl font-bold ${color}`}>{value}</p>
              <p className="text-xs text-slate-500 mt-0.5">{label}</p>
            </div>
          ))}
        </div>
      )}

      {/* Filters */}
      <div className="flex gap-2">
        <div className="relative">
          <Building2 size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
          <input className="pl-8 pr-3 py-2 border border-slate-200 rounded-lg text-sm w-52 focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Search tenants..." value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} />
        </div>
        <select value={statusFilter} onChange={e => { setStatusFilter(e.target.value); setPage(1); }}
          className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
          <option value="">All Statuses</option>
          {TENANT_STATUSES.map(s => <option key={s.value} value={s.value}>{s.label}</option>)}
        </select>
      </div>

      <div className="flex gap-4">
        {/* Table */}
        <div className="flex-1 bg-white rounded-xl border border-slate-200 overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-slate-50 border-b border-slate-200">
              <tr>
                {['Tenant','Email','Plan','Status','Users','Created',''].map(h => (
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
                  <div className="flex flex-col items-center gap-3 text-slate-400">
                    <Building2 size={40} strokeWidth={1.5} />
                    <p className="font-medium text-slate-600">No tenants found</p>
                    <button onClick={() => setModal({ type: 'form' })} className="mt-2 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm">
                      Create Tenant
                    </button>
                  </div>
                </td></tr>
              ) : items.map((t: any) => {
                const statusInfo = TENANT_STATUSES.find(s => s.value === t.statusName) ?? { color: 'bg-slate-100 text-slate-600' };
                const planInfo   = SUBSCRIPTION_PLANS.find(p => p.value === t.subscriptionPlan);
                return (
                  <tr key={t.id} className={`hover:bg-slate-50 cursor-pointer ${detail?.id === t.id ? 'bg-blue-50' : ''}`}
                    onClick={() => setDetail(detail?.id === t.id ? null : t)}>
                    <td className="px-4 py-3">
                      <p className="font-medium text-slate-800">{t.displayName}</p>
                      <p className="text-xs text-slate-400 font-mono">{t.name}</p>
                    </td>
                    <td className="px-4 py-3 text-xs text-slate-500">{t.contactEmail}</td>
                    <td className="px-4 py-3">
                      <span className="text-xs bg-blue-100 text-blue-700 px-2 py-0.5 rounded-full font-medium">{planInfo?.label ?? t.subscriptionPlanName}</span>
                    </td>
                    <td className="px-4 py-3">
                      <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-medium ${statusInfo.color}`}>{t.statusName}</span>
                    </td>
                    <td className="px-4 py-3 text-xs text-slate-500">{t.currentUserCount}</td>
                    <td className="px-4 py-3 text-xs text-slate-400">{new Date(t.createdAt).toLocaleDateString()}</td>
                    <td className="px-4 py-3">
                      <button onClick={e => { e.stopPropagation(); setModal({ type: 'form', tenant: t }); }}
                        className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                        <Pencil size={14} />
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>

        {/* Detail panel */}
        {detail && (
          <TenantDetailPanel tenant={detail} onClose={() => setDetail(null)} />
        )}
      </div>

      {/* Pagination */}
      {totalPages > 1 && (
        <div className="flex items-center justify-between text-sm text-slate-600">
          <span>Page {page} of {totalPages}</span>
          <div className="flex gap-1">
            <button onClick={() => setPage(p => Math.max(1, p - 1))} disabled={page === 1}
              className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-50 disabled:opacity-40">
              <ChevronLeft size={16} />
            </button>
            <button onClick={() => setPage(p => Math.min(totalPages, p + 1))} disabled={page >= totalPages}
              className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-50 disabled:opacity-40">
              <ChevronRight size={16} />
            </button>
          </div>
        </div>
      )}

      {modal?.type === 'form' && <TenantFormModal tenant={modal.tenant} onClose={() => setModal(null)} />}
    </div>
  );
}
