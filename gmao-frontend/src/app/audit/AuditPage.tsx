import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Shield, Search, Download, ChevronLeft, ChevronRight, X, AlertCircle, Clock } from 'lucide-react';
import { auditApi } from '@/features/audit/api/auditApi';

const ACTION_TYPES = ['Create','Read','Update','Delete','Login','Logout','Export','Import','Approve','Reject','Assign','Complete','Cancel','Archive','Restore'];
const ENTITY_TYPES = ['User','Equipment','WorkOrder','Inventory','SparePart','Document','Schedule','Tenant','Settings','Report','Notification'];
const SEVERITY_COLORS: Record<string, string> = {
  Info:     'bg-blue-100 text-blue-700',
  Warning:  'bg-amber-100 text-amber-700',
  Error:    'bg-red-100 text-red-700',
  Critical: 'bg-red-600 text-white',
};
const ACTION_COLORS: Record<string, string> = {
  Create:   'bg-emerald-100 text-emerald-700',
  Update:   'bg-blue-100 text-blue-700',
  Delete:   'bg-red-100 text-red-700',
  Login:    'bg-purple-100 text-purple-700',
  Logout:   'bg-slate-100 text-slate-600',
  Complete: 'bg-teal-100 text-teal-700',
  Export:   'bg-orange-100 text-orange-700',
};

function DetailModal({ log, onClose }: { log: any; onClose: () => void }) {
  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-2xl max-h-[85vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">Audit Log Detail</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4 text-sm">
          <div className="grid grid-cols-2 gap-3">
            {[
              ['Action',       log.action],
              ['Entity Type',  log.entityType],
              ['Entity Name',  log.entityName || '—'],
              ['Entity ID',    log.entityId || '—'],
              ['User',         log.userEmail || log.userName || '—'],
              ['Service',      log.serviceName || '—'],
              ['IP Address',   log.ipAddress || '—'],
              ['Timestamp',    new Date(log.timestamp).toLocaleString()],
              ['Success',      log.success ? '✓ Yes' : '✗ No'],
              ['Correlation',  log.correlationId || '—'],
            ].map(([label, value]) => (
              <div key={label as string}>
                <p className="text-xs text-slate-400 mb-0.5">{label}</p>
                <p className="text-slate-700 font-medium text-xs break-all">{value}</p>
              </div>
            ))}
          </div>
          {log.errorMessage && (
            <div className="bg-red-50 border border-red-200 rounded-lg p-3">
              <p className="text-xs font-medium text-red-600 mb-1">Error</p>
              <p className="text-xs text-red-700">{log.errorMessage}</p>
            </div>
          )}
          {log.changes && Object.keys(log.changes).length > 0 && (
            <div>
              <p className="text-xs font-medium text-slate-500 mb-2">Changes</p>
              <div className="bg-slate-50 rounded-lg p-3 space-y-1">
                {Object.entries(log.changes).map(([k, v]) => (
                  <div key={k} className="flex gap-2 text-xs">
                    <span className="text-slate-500 font-medium w-32 flex-shrink-0">{k}:</span>
                    <span className="text-slate-700 break-all">{String(v)}</span>
                  </div>
                ))}
              </div>
            </div>
          )}
          {log.oldValues && (
            <div>
              <p className="text-xs font-medium text-slate-500 mb-1">Old Values</p>
              <pre className="bg-red-50 border border-red-100 rounded-lg p-3 text-xs text-red-800 overflow-x-auto whitespace-pre-wrap break-all">{log.oldValues}</pre>
            </div>
          )}
          {log.newValues && (
            <div>
              <p className="text-xs font-medium text-slate-500 mb-1">New Values</p>
              <pre className="bg-emerald-50 border border-emerald-100 rounded-lg p-3 text-xs text-emerald-800 overflow-x-auto whitespace-pre-wrap break-all">{log.newValues}</pre>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export function AuditPage() {
  const [tab, setTab] = useState<'logs' | 'security'>('logs');
  const [page, setPage]       = useState(1);
  const [search, setSearch]   = useState('');
  const [entityType, setEntityType] = useState('');
  const [action, setAction]   = useState('');
  const [from, setFrom]       = useState('');
  const [to, setTo]           = useState('');
  const [selected, setSelected] = useState<any>(null);
  const PAGE_SIZE = 50;

  // Audit logs query
  const { data: logsData, isLoading: logsLoading } = useQuery({
    queryKey: ['audit-logs', page, search, entityType, action, from, to],
    queryFn: () => auditApi.search({
      query:      search  || undefined,
      entityType: entityType || undefined,
      action:     action  || undefined,
      from:       from    || undefined,
      to:         to      || undefined,
      page,
      pageSize:   PAGE_SIZE,
    }),
    enabled: tab === 'logs',
  });

  // Security events query
  const { data: secData, isLoading: secLoading } = useQuery({
    queryKey: ['audit-security', page, from, to],
    queryFn: () => auditApi.getSecurityAlerts({ from: from || undefined, to: to || undefined, page, pageSize: PAGE_SIZE }),
    enabled: tab === 'security',
  });

  // Stats query (always loaded)
  const { data: stats } = useQuery({
    queryKey: ['audit-stats'],
    queryFn: () => auditApi.getStats(),
  });

  const logs: any[] = logsData?.items ?? [];
  const totalLogs   = logsData?.total ?? 0;
  const secItems: any[] = secData?.items ?? [];
  const totalSec    = secData?.total ?? 0;
  const totalPages  = Math.ceil((tab === 'logs' ? totalLogs : totalSec) / PAGE_SIZE);
  const isLoading   = tab === 'logs' ? logsLoading : secLoading;

  const handleExport = () => {
    const url = auditApi.exportUrl({ entityType: entityType || undefined, action: action || undefined, from: from || undefined, to: to || undefined });
    window.open(url, '_blank');
  };

  const clearFilters = () => { setSearch(''); setEntityType(''); setAction(''); setFrom(''); setTo(''); setPage(1); };

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Audit Trail</h1>
          <p className="text-sm text-slate-500">System-wide activity log</p>
        </div>
        <button onClick={handleExport}
          className="flex items-center gap-2 px-3 py-2 border border-slate-200 rounded-lg text-sm text-slate-600 hover:bg-slate-50">
          <Download size={15} /> Export CSV
        </button>
      </div>

      {/* Stats row */}
      {stats && (
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-3">
          {[
            { label: 'Total Events', value: stats.totalLogs ?? 0, color: 'text-blue-600' },
            { label: 'Create/Update', value: ((stats.byAction?.Create ?? 0) + (stats.byAction?.Update ?? 0)), color: 'text-emerald-600' },
            { label: 'Delete', value: stats.byAction?.Delete ?? 0, color: 'text-red-600' },
            { label: 'Auth Events', value: ((stats.byAction?.Login ?? 0) + (stats.byAction?.Logout ?? 0)), color: 'text-purple-600' },
          ].map(({ label, value, color }) => (
            <div key={label} className="bg-white rounded-xl border border-slate-200 p-4">
              <p className={`text-2xl font-bold ${color}`}>{value}</p>
              <p className="text-xs text-slate-500 mt-0.5">{label}</p>
            </div>
          ))}
        </div>
      )}

      {/* Tabs */}
      <div className="flex gap-1 bg-slate-100 rounded-lg p-1 w-fit">
        {([['logs','Audit Logs'],['security','Security Events']] as const).map(([id, label]) => (
          <button key={id} onClick={() => { setTab(id); setPage(1); }}
            className={`px-4 py-1.5 rounded-md text-sm font-medium transition-colors ${tab === id ? 'bg-white text-slate-800 shadow-sm' : 'text-slate-500 hover:text-slate-700'}`}>
            {label}
          </button>
        ))}
      </div>

      {/* Filters */}
      {tab === 'logs' && (
        <div className="flex flex-wrap gap-2">
          <div className="relative">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
            <input className="pl-8 pr-3 py-2 border border-slate-200 rounded-lg text-sm w-52 focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Search email, entity, service..." value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} />
          </div>
          <select value={entityType} onChange={e => { setEntityType(e.target.value); setPage(1); }}
            className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
            <option value="">All Entity Types</option>
            {ENTITY_TYPES.map(t => <option key={t} value={t}>{t}</option>)}
          </select>
          <select value={action} onChange={e => { setAction(e.target.value); setPage(1); }}
            className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
            <option value="">All Actions</option>
            {ACTION_TYPES.map(a => <option key={a} value={a}>{a}</option>)}
          </select>
          <input type="date" value={from} onChange={e => { setFrom(e.target.value); setPage(1); }}
            className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600" />
          <input type="date" value={to} onChange={e => { setTo(e.target.value); setPage(1); }}
            className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600" />
          {(search || entityType || action || from || to) && (
            <button onClick={clearFilters} className="flex items-center gap-1 px-3 py-2 text-sm text-slate-500 hover:text-slate-700">
              <X size={14} /> Clear
            </button>
          )}
        </div>
      )}

      {/* Table */}
      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        {tab === 'logs' ? (
          <table className="w-full text-sm">
            <thead className="bg-slate-50 border-b border-slate-200">
              <tr>
                {['Timestamp','Entity','Action','User','Service','Status',''].map(h => (
                  <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {isLoading ? Array.from({ length: 8 }).map((_, i) => (
                <tr key={i}>{Array.from({ length: 7 }).map((_, j) => (
                  <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
                ))}</tr>
              )) : logs.length === 0 ? (
                <tr><td colSpan={7} className="px-4 py-16 text-center">
                  <div className="flex flex-col items-center gap-2 text-slate-400">
                    <Clock size={32} strokeWidth={1.5} />
                    <p className="font-medium text-slate-600">No audit logs found</p>
                    <p className="text-xs">Events will appear here as system activity occurs.</p>
                  </div>
                </td></tr>
              ) : logs.map((log: any) => (
                <tr key={log.id} className="hover:bg-slate-50 cursor-pointer" onClick={() => setSelected(log)}>
                  <td className="px-4 py-3 text-xs text-slate-500 whitespace-nowrap">
                    {new Date(log.timestamp).toLocaleString()}
                  </td>
                  <td className="px-4 py-3">
                    <span className="text-xs font-medium text-slate-700">{log.entityType}</span>
                    {log.entityName && <p className="text-xs text-slate-400">{log.entityName}</p>}
                  </td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-medium ${ACTION_COLORS[log.action] ?? 'bg-slate-100 text-slate-600'}`}>
                      {log.action}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-xs text-slate-500">{log.userEmail ?? '—'}</td>
                  <td className="px-4 py-3 text-xs text-slate-400">{log.serviceName ?? '—'}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex items-center gap-1 text-xs font-medium ${log.success ? 'text-emerald-600' : 'text-red-600'}`}>
                      {log.success ? '✓' : '✗'} {log.success ? 'OK' : 'Failed'}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <button className="text-xs text-blue-500 hover:text-blue-700">Details</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        ) : (
          <table className="w-full text-sm">
            <thead className="bg-slate-50 border-b border-slate-200">
              <tr>
                {['Timestamp','Event Type','Severity','User','IP','Requires Action',''].map(h => (
                  <th key={h} className="text-left px-4 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wide">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {isLoading ? Array.from({ length: 8 }).map((_, i) => (
                <tr key={i}>{Array.from({ length: 7 }).map((_, j) => (
                  <td key={j} className="px-4 py-3"><div className="h-4 bg-slate-100 rounded animate-pulse" /></td>
                ))}</tr>
              )) : secItems.length === 0 ? (
                <tr><td colSpan={7} className="px-4 py-16 text-center">
                  <div className="flex flex-col items-center gap-2 text-slate-400">
                    <Shield size={32} strokeWidth={1.5} />
                    <p className="font-medium text-slate-600">No security alerts</p>
                    <p className="text-xs">Security events requiring attention will appear here.</p>
                  </div>
                </td></tr>
              ) : secItems.map((ev: any) => (
                <tr key={ev.id} className="hover:bg-slate-50">
                  <td className="px-4 py-3 text-xs text-slate-500 whitespace-nowrap">{new Date(ev.timestamp).toLocaleString()}</td>
                  <td className="px-4 py-3 text-xs font-medium text-slate-700">{ev.eventType}</td>
                  <td className="px-4 py-3">
                    <span className={`inline-flex px-2 py-0.5 rounded-full text-xs font-medium ${SEVERITY_COLORS[ev.severity] ?? 'bg-slate-100 text-slate-600'}`}>
                      {ev.severity}
                    </span>
                  </td>
                  <td className="px-4 py-3 text-xs text-slate-500">{ev.userEmail ?? ev.userId ?? '—'}</td>
                  <td className="px-4 py-3 text-xs text-slate-400">{ev.ipAddress ?? '—'}</td>
                  <td className="px-4 py-3">
                    {ev.requiresAction && (
                      <span className="flex items-center gap-1 text-xs text-amber-600 font-medium">
                        <AlertCircle size={12} /> Action needed
                      </span>
                    )}
                  </td>
                  <td className="px-4 py-3">
                    <button onClick={() => setSelected(ev)} className="text-xs text-blue-500 hover:text-blue-700">Details</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Pagination */}
      {totalPages > 1 && (
        <div className="flex items-center justify-between text-sm text-slate-600">
          <span>Page {page} of {totalPages} ({tab === 'logs' ? totalLogs : totalSec} records)</span>
          <div className="flex gap-1">
            <button onClick={() => setPage(p => Math.max(1, p - 1))} disabled={page === 1}
              className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-50 disabled:opacity-40 disabled:cursor-not-allowed">
              <ChevronLeft size={16} />
            </button>
            <button onClick={() => setPage(p => Math.min(totalPages, p + 1))} disabled={page >= totalPages}
              className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-50 disabled:opacity-40 disabled:cursor-not-allowed">
              <ChevronRight size={16} />
            </button>
          </div>
        </div>
      )}

      {selected && <DetailModal log={selected} onClose={() => setSelected(null)} />}
    </div>
  );
}
