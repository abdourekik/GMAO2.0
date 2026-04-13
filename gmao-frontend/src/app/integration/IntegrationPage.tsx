import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plug, Plus, Pencil, Trash2, X, AlertTriangle, Play, Mail, CheckCircle2, XCircle, ChevronDown, ChevronRight } from 'lucide-react';
import { integrationApi, WEBHOOK_EVENT_PATTERNS } from '@/features/integration/api/integrationApi';

// ─── Webhook Modal ──────────────────────────────────────────────────────────────

function WebhookModal({ webhook, onClose }: { webhook?: any; onClose: () => void }) {
  const qc = useQueryClient();
  const isEdit = !!webhook;
  const [form, setForm] = useState({
    name:               webhook?.name        ?? '',
    description:        webhook?.description ?? '',
    url:                webhook?.url         ?? '',
    secret:             '',
    maxRetries:         String(webhook?.maxRetries        ?? 3),
    retryDelaySeconds:  String(webhook?.retryDelaySeconds ?? 60),
  });
  const [events, setEvents] = useState<string[]>(webhook?.events ?? []);
  const [customEvent, setCustomEvent] = useState('');
  const [errMsg, setErrMsg] = useState('');
  const set = (k: string, v: string) => setForm(f => ({ ...f, [k]: v }));

  const save = useMutation({
    mutationFn: () => {
      if (!form.name || !form.url) throw new Error('Name and URL are required');
      if (events.length === 0) throw new Error('At least one event pattern is required');
      if (isEdit) {
        return integrationApi.updateWebhook(webhook.id, {
          name:               form.name          || undefined,
          description:        form.description   || undefined,
          url:                form.url           || undefined,
          secret:             form.secret        || undefined,
          events,
          maxRetries:         parseInt(form.maxRetries),
          retryDelaySeconds:  parseInt(form.retryDelaySeconds),
        });
      }
      return integrationApi.createWebhook({
        name:               form.name,
        description:        form.description || undefined,
        url:                form.url,
        secret:             form.secret || undefined,
        events,
        maxRetries:         parseInt(form.maxRetries),
        retryDelaySeconds:  parseInt(form.retryDelaySeconds),
      });
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['webhooks'] }); onClose(); },
    onError: (err: any) => {
      setErrMsg(err?.response?.data?.message ?? err?.message ?? 'Save failed');
    },
  });

  const addEvent = (e: string) => { if (e && !events.includes(e)) setEvents(ev => [...ev, e]); };
  const removeEvent = (e: string) => setEvents(ev => ev.filter(x => x !== e));

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">{isEdit ? 'Edit Webhook' : 'Create Webhook'}</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Name <span className="text-red-500">*</span></label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.name} onChange={e => set('name', e.target.value)} placeholder="My Webhook" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Endpoint URL <span className="text-red-500">*</span></label>
            <input type="url" className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.url} onChange={e => set('url', e.target.value)} placeholder="https://your-server.com/webhook" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Secret (HMAC signing)</label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.secret} onChange={e => set('secret', e.target.value)} placeholder="Leave blank to auto-generate" />
          </div>

          {/* Events */}
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-2">Event Patterns <span className="text-red-500">*</span></label>
            <div className="flex flex-wrap gap-1.5 mb-2">
              {events.map(ev => (
                <span key={ev} className="flex items-center gap-1 bg-blue-100 text-blue-700 px-2 py-0.5 rounded text-xs font-mono">
                  {ev}
                  <button onClick={() => removeEvent(ev)}><X size={11} /></button>
                </span>
              ))}
            </div>
            <div className="flex gap-2">
              <select onChange={e => { if (e.target.value) addEvent(e.target.value); e.target.value = ''; }}
                className="flex-1 border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
                <option value="">Quick add pattern...</option>
                {WEBHOOK_EVENT_PATTERNS.map(p => <option key={p} value={p}>{p}</option>)}
              </select>
            </div>
            <div className="flex gap-2 mt-2">
              <input className="flex-1 border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={customEvent} onChange={e => setCustomEvent(e.target.value)} placeholder="Custom pattern: equipment.*" />
              <button onClick={() => { addEvent(customEvent); setCustomEvent(''); }}
                className="px-3 py-2 bg-slate-100 text-slate-600 rounded-lg text-sm hover:bg-slate-200">Add</button>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Max Retries</label>
              <input type="number" min="0" max="10"
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.maxRetries} onChange={e => set('maxRetries', e.target.value)} />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Retry Delay (s)</label>
              <input type="number" min="5"
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.retryDelaySeconds} onChange={e => set('retryDelaySeconds', e.target.value)} />
            </div>
          </div>

          {errMsg && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={13} /> {errMsg}</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => save.mutate()} disabled={save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : isEdit ? 'Save Changes' : 'Create Webhook'}
          </button>
        </div>
      </div>
    </div>
  );
}

// ─── Email Template Modal ───────────────────────────────────────────────────────

function EmailTemplateModal({ onClose }: { onClose: () => void }) {
  const qc = useQueryClient();
  const [form, setForm] = useState({
    name: '', subject: '', body: '', plainTextBody: '', variables: '', category: 'General', isHtml: true,
  });
  const set = (k: string, v: string | boolean) => setForm(f => ({ ...f, [k]: v }));
  const [errMsg, setErrMsg] = useState('');

  const save = useMutation({
    mutationFn: () => {
      if (!form.name || !form.subject || !form.body) throw new Error('Name, subject and body are required');
      return integrationApi.createEmailTemplate({
        name: form.name, subject: form.subject, body: form.body,
        plainTextBody: form.plainTextBody || undefined,
        variables: form.variables || undefined,
        isHtml: form.isHtml, category: form.category,
      });
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['email-templates'] }); onClose(); },
    onError: (err: any) => setErrMsg(err?.response?.data?.message ?? err?.message ?? 'Save failed'),
  });

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">Create Email Template</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Name <span className="text-red-500">*</span></label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.name} onChange={e => set('name', e.target.value)} placeholder="work_order_created" />
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Category</label>
              <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                value={form.category} onChange={e => set('category', e.target.value)} />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Subject <span className="text-red-500">*</span></label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.subject} onChange={e => set('subject', e.target.value)} placeholder="Work Order {{title}} Created" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Body <span className="text-red-500">*</span></label>
            <textarea rows={5} className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none font-mono"
              value={form.body} onChange={e => set('body', e.target.value)} placeholder="<h1>Hello {{userName}}</h1>" />
          </div>
          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Variables (comma-separated)</label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={form.variables} onChange={e => set('variables', e.target.value)} placeholder="userName,title,dueDate" />
          </div>
          <label className="flex items-center gap-2 cursor-pointer">
            <input type="checkbox" checked={form.isHtml} onChange={e => set('isHtml', e.target.checked)} className="w-4 h-4 rounded text-blue-600" />
            <span className="text-sm text-slate-700">HTML template</span>
          </label>
          {errMsg && <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={13} /> {errMsg}</p>}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => save.mutate()} disabled={save.isPending}
            className="px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            {save.isPending ? 'Saving...' : 'Create Template'}
          </button>
        </div>
      </div>
    </div>
  );
}

// ─── Deliveries sub-panel ──────────────────────────────────────────────────────

function DeliveriesPanel({ webhookId, onClose }: { webhookId: string; onClose: () => void }) {
  const { data, isLoading } = useQuery({
    queryKey: ['webhook-deliveries', webhookId],
    queryFn: () => integrationApi.getDeliveries(webhookId, { pageSize: 20 }),
  });
  const items: any[] = data?.items ?? [];

  return (
    <div className="bg-white border border-slate-200 rounded-xl overflow-hidden mt-2">
      <div className="flex items-center justify-between px-4 py-3 border-b bg-slate-50">
        <p className="text-xs font-semibold text-slate-600">Recent Deliveries</p>
        <button onClick={onClose} className="text-slate-400 hover:text-slate-600"><X size={14} /></button>
      </div>
      {isLoading ? (
        <div className="p-4 space-y-2">{Array.from({length: 3}).map((_,i) => <div key={i} className="h-8 bg-slate-100 rounded animate-pulse" />)}</div>
      ) : items.length === 0 ? (
        <p className="p-4 text-xs text-slate-400 text-center">No deliveries yet.</p>
      ) : (
        <div className="divide-y divide-slate-100 max-h-64 overflow-y-auto">
          {items.map((d: any) => (
            <div key={d.id} className="flex items-center gap-3 px-4 py-2.5">
              {d.status === 'Delivered' || d.responseStatusCode < 300
                ? <CheckCircle2 size={14} className="text-emerald-500 flex-shrink-0" />
                : <XCircle size={14} className="text-red-500 flex-shrink-0" />
              }
              <div className="flex-1 min-w-0">
                <p className="text-xs text-slate-700 font-mono truncate">{d.eventType}</p>
                <p className="text-xs text-slate-400">{d.responseStatusCode ? `HTTP ${d.responseStatusCode}` : d.status} · {d.responseTimeMs ? `${d.responseTimeMs}ms` : '—'}</p>
              </div>
              <p className="text-xs text-slate-400 flex-shrink-0">{new Date(d.createdAt).toLocaleTimeString()}</p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

// ─── Main Page ─────────────────────────────────────────────────────────────────

export function IntegrationPage() {
  const qc = useQueryClient();
  const [tab, setTab] = useState<'webhooks' | 'email'>('webhooks');
  const [modal, setModal] = useState<{ type: 'webhook'; data?: any } | { type: 'email' } | null>(null);
  const [deliveryId, setDeliveryId] = useState<string | null>(null);

  // Webhooks
  const { data: whData, isLoading: whLoading } = useQuery({
    queryKey: ['webhooks'],
    queryFn: () => integrationApi.getWebhooks({ pageSize: 50 }),
    enabled: tab === 'webhooks',
  });
  const webhooks: any[] = whData?.items ?? [];

  // Email templates
  const { data: etData, isLoading: etLoading } = useQuery({
    queryKey: ['email-templates'],
    queryFn: () => integrationApi.getEmailTemplates({ pageSize: 50 }),
    enabled: tab === 'email',
  });
  const templates: any[] = etData?.items ?? [];

  const deleteWebhook = useMutation({
    mutationFn: (id: string) => integrationApi.deleteWebhook(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['webhooks'] }),
  });

  const testWebhook = useMutation({
    mutationFn: (id: string) => integrationApi.testWebhook(id),
  });

  const deleteTemplate = useMutation({
    mutationFn: (id: string) => integrationApi.deleteEmailTemplate(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['email-templates'] }),
  });

  const toggleActive = useMutation({
    mutationFn: ({ id, isActive }: { id: string; isActive: boolean }) =>
      integrationApi.updateWebhook(id, { isActive }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['webhooks'] }),
  });

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Integration</h1>
          <p className="text-sm text-slate-500">Webhooks, email templates and data export</p>
        </div>
        {tab === 'webhooks' && (
          <button onClick={() => setModal({ type: 'webhook' })}
            className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
            <Plus size={16} /> Add Webhook
          </button>
        )}
        {tab === 'email' && (
          <button onClick={() => setModal({ type: 'email' })}
            className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
            <Plus size={16} /> Add Template
          </button>
        )}
      </div>

      {/* Tabs */}
      <div className="flex gap-1 bg-slate-100 rounded-lg p-1 w-fit">
        {([['webhooks','Webhooks'],['email','Email Templates']] as const).map(([id, label]) => (
          <button key={id} onClick={() => setTab(id)}
            className={`px-4 py-1.5 rounded-md text-sm font-medium transition-colors ${tab === id ? 'bg-white text-slate-800 shadow-sm' : 'text-slate-500 hover:text-slate-700'}`}>
            {label}
          </button>
        ))}
      </div>

      {/* Webhooks tab */}
      {tab === 'webhooks' && (
        <div className="space-y-3">
          {whLoading ? Array.from({ length: 3 }).map((_, i) => (
            <div key={i} className="h-20 bg-slate-100 rounded-xl animate-pulse" />
          )) : webhooks.length === 0 ? (
            <div className="flex flex-col items-center gap-3 py-20 text-slate-400">
              <Plug size={40} strokeWidth={1.5} />
              <p className="font-medium text-slate-600">No webhooks configured</p>
              <p className="text-sm">Add a webhook to receive real-time event notifications.</p>
              <button onClick={() => setModal({ type: 'webhook' })} className="mt-2 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm">
                Add Webhook
              </button>
            </div>
          ) : webhooks.map((wh: any) => (
            <div key={wh.id}>
              <div className="bg-white border border-slate-200 rounded-xl p-4">
                <div className="flex items-start gap-3">
                  <div className={`w-2.5 h-2.5 rounded-full mt-1 flex-shrink-0 ${wh.isActive ? 'bg-emerald-500' : 'bg-slate-300'}`} />
                  <div className="flex-1 min-w-0">
                    <div className="flex items-center gap-2 flex-wrap">
                      <p className="font-medium text-slate-800 text-sm">{wh.name}</p>
                      {wh.description && <span className="text-xs text-slate-400">— {wh.description}</span>}
                    </div>
                    <p className="text-xs text-slate-500 font-mono mt-0.5 truncate">{wh.url}</p>
                    <div className="flex flex-wrap gap-1 mt-2">
                      {(wh.events ?? []).slice(0, 6).map((ev: string) => (
                        <span key={ev} className="text-xs bg-blue-50 text-blue-600 px-2 py-0.5 rounded font-mono">{ev}</span>
                      ))}
                      {(wh.events ?? []).length > 6 && (
                        <span className="text-xs text-slate-400">+{wh.events.length - 6} more</span>
                      )}
                    </div>
                    <div className="flex gap-4 mt-2 text-xs text-slate-400">
                      <span>Delivered: <span className="text-emerald-600 font-medium">{wh.successfulDeliveries}</span></span>
                      <span>Failed: <span className="text-red-500 font-medium">{wh.failedDeliveries}</span></span>
                      <span>Retries: {wh.maxRetries}</span>
                    </div>
                  </div>
                  <div className="flex items-center gap-1 flex-shrink-0">
                    <button onClick={() => setDeliveryId(deliveryId === wh.id ? null : wh.id)} title="View deliveries"
                      className="p-1.5 text-slate-400 hover:text-slate-600 hover:bg-slate-50 rounded-lg">
                      {deliveryId === wh.id ? <ChevronDown size={14} /> : <ChevronRight size={14} />}
                    </button>
                    <button onClick={() => testWebhook.mutate(wh.id)} disabled={testWebhook.isPending} title="Send test"
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                      <Play size={14} />
                    </button>
                    <button onClick={() => toggleActive.mutate({ id: wh.id, isActive: !wh.isActive })}
                      className={`p-1.5 rounded-lg text-xs font-medium ${wh.isActive ? 'text-emerald-600 hover:bg-emerald-50' : 'text-slate-400 hover:bg-slate-50'}`}
                      title={wh.isActive ? 'Disable' : 'Enable'}>
                      {wh.isActive ? '✓' : '○'}
                    </button>
                    <button onClick={() => setModal({ type: 'webhook', data: wh })}
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                      <Pencil size={14} />
                    </button>
                    <button onClick={() => { if (confirm(`Delete "${wh.name}"?`)) deleteWebhook.mutate(wh.id); }}
                      className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg">
                      <Trash2 size={14} />
                    </button>
                  </div>
                </div>
              </div>
              {deliveryId === wh.id && <DeliveriesPanel webhookId={wh.id} onClose={() => setDeliveryId(null)} />}
            </div>
          ))}
        </div>
      )}

      {/* Email Templates tab */}
      {tab === 'email' && (
        <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-slate-50 border-b border-slate-200">
              <tr>
                {['Name','Subject','Category','Variables','Active',''].map(h => (
                  <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {etLoading ? Array.from({ length: 4 }).map((_, i) => (
                <tr key={i}>{Array.from({ length: 6 }).map((_, j) => (
                  <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
                ))}</tr>
              )) : templates.length === 0 ? (
                <tr><td colSpan={6} className="px-4 py-16 text-center">
                  <div className="flex flex-col items-center gap-3 text-slate-400">
                    <Mail size={40} strokeWidth={1.5} />
                    <p className="font-medium text-slate-600">No email templates</p>
                    <button onClick={() => setModal({ type: 'email' })} className="mt-2 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm">
                      Add Template
                    </button>
                  </div>
                </td></tr>
              ) : templates.map((t: any) => (
                <tr key={t.id} className="hover:bg-slate-50">
                  <td className="px-4 py-3 font-medium text-slate-800">{t.name}</td>
                  <td className="px-4 py-3 text-slate-500 text-xs">{t.subject}</td>
                  <td className="px-4 py-3">
                    <span className="text-xs bg-slate-100 text-slate-600 px-2 py-0.5 rounded-full">{t.category}</span>
                  </td>
                  <td className="px-4 py-3 text-xs text-slate-400 font-mono">{t.variables ?? '—'}</td>
                  <td className="px-4 py-3">
                    <span className={`text-xs font-medium ${t.isActive ? 'text-emerald-600' : 'text-slate-400'}`}>
                      {t.isActive ? '✓ Active' : '○ Inactive'}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <button onClick={() => { if (confirm(`Delete template "${t.name}"?`)) deleteTemplate.mutate(t.id); }}
                      className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg">
                      <Trash2 size={14} />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modal?.type === 'webhook' && <WebhookModal webhook={modal.data} onClose={() => setModal(null)} />}
      {modal?.type === 'email'   && <EmailTemplateModal onClose={() => setModal(null)} />}
    </div>
  );
}
