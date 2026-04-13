import { useState, useRef } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { FileText, Upload, Trash2, Download, Search, X, AlertTriangle, ChevronLeft, ChevronRight, CloudUpload } from 'lucide-react';
import { documentApi, DOCUMENT_CATEGORIES, DOCUMENT_ENTITY_TYPES } from '@/features/documents/api/documentApi';
import { useAuthStore } from '@/features/auth/stores/authStore';

function UploadModal({ onClose }: { onClose: () => void }) {
  const qc = useQueryClient();
  const fileRef = useRef<HTMLInputElement>(null);
  const [file, setFile] = useState<File | null>(null);
  const [category, setCategory] = useState('10');   // Other = 10
  const [entityType, setEntityType] = useState('');
  const [entityId, setEntityId] = useState('');
  const [entityName, setEntityName] = useState('');
  const [description, setDescription] = useState('');
  const [tags, setTags] = useState('');
  const [isDragging, setIsDragging] = useState(false);
  const [errMsg, setErrMsg] = useState('');

  const upload = useMutation({
    mutationFn: () => {
      if (!file) throw new Error('No file selected');
      return documentApi.upload(file, parseInt(category), {
        description: description || undefined,
        tags:        tags        || undefined,
        entityType:  entityType  ? parseInt(entityType) : undefined,
        entityId:    entityId    || undefined,
        entityName:  entityName  || undefined,
      });
    },
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['documents'] }); onClose(); },
    onError: (err: any) => {
      const msg = err?.response?.data?.message ?? err?.message ?? 'Upload failed';
      setErrMsg(msg);
    },
  });

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    const f = e.dataTransfer.files[0];
    if (f) setFile(f);
  };

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-xl w-full max-w-lg max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between p-5 border-b">
          <h2 className="font-semibold text-slate-800">Upload Document</h2>
          <button onClick={onClose}><X size={20} className="text-slate-400" /></button>
        </div>
        <div className="p-5 space-y-4">
          {/* Drop zone */}
          <div
            onDrop={handleDrop}
            onDragOver={e => { e.preventDefault(); setIsDragging(true); }}
            onDragLeave={() => setIsDragging(false)}
            onClick={() => fileRef.current?.click()}
            className={`border-2 border-dashed rounded-xl p-8 text-center cursor-pointer transition-colors ${
              isDragging ? 'border-blue-400 bg-blue-50' : 'border-slate-200 hover:border-slate-300 hover:bg-slate-50'
            }`}>
            <input ref={fileRef} type="file" className="hidden"
              onChange={e => { const f = e.target.files?.[0]; if (f) setFile(f); }} />
            {file ? (
              <div>
                <FileText size={28} className="mx-auto text-blue-500 mb-2" />
                <p className="font-medium text-slate-700 text-sm">{file.name}</p>
                <p className="text-xs text-slate-400">{(file.size / 1024).toFixed(1)} KB</p>
              </div>
            ) : (
              <div>
                <CloudUpload size={28} className="mx-auto text-slate-300 mb-2" />
                <p className="text-sm text-slate-500">Drag & drop a file, or click to browse</p>
                <p className="text-xs text-slate-400 mt-1">Up to 50 MB</p>
              </div>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Category <span className="text-red-500">*</span></label>
              <select value={category} onChange={e => setCategory(e.target.value)}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500">
                {DOCUMENT_CATEGORIES.map(c => <option key={c.value} value={c.value}>{c.label}</option>)}
              </select>
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-600 mb-1">Related To</label>
              <select value={entityType} onChange={e => setEntityType(e.target.value)}
                className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
                <option value="">None</option>
                {DOCUMENT_ENTITY_TYPES.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
              </select>
            </div>
          </div>

          {entityType && (
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-slate-600 mb-1">Entity ID</label>
                <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={entityId} onChange={e => setEntityId(e.target.value)} placeholder="UUID" />
              </div>
              <div>
                <label className="block text-xs font-medium text-slate-600 mb-1">Entity Name</label>
                <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={entityName} onChange={e => setEntityName(e.target.value)} placeholder="Optional name" />
              </div>
            </div>
          )}

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Description</label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={description} onChange={e => setDescription(e.target.value)} placeholder="Optional description" />
          </div>

          <div>
            <label className="block text-xs font-medium text-slate-600 mb-1">Tags</label>
            <input className="w-full border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              value={tags} onChange={e => setTags(e.target.value)} placeholder="maintenance, filter, pump..." />
          </div>

          {errMsg && (
            <p className="text-xs text-red-500 flex items-center gap-1"><AlertTriangle size={13} /> {errMsg}</p>
          )}
        </div>
        <div className="flex justify-end gap-2 px-5 py-4 border-t bg-slate-50 rounded-b-xl">
          <button onClick={onClose} className="px-4 py-2 text-sm border border-slate-200 rounded-lg hover:bg-slate-100">Cancel</button>
          <button onClick={() => upload.mutate()} disabled={!file || upload.isPending}
            className="flex items-center gap-2 px-4 py-2 text-sm bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">
            <Upload size={14} /> {upload.isPending ? 'Uploading...' : 'Upload'}
          </button>
        </div>
      </div>
    </div>
  );
}

export function DocumentsPage() {
  const qc = useQueryClient();
  const token = useAuthStore(s => s.token);
  const [showUpload, setShowUpload] = useState(false);
  const [search, setSearch]         = useState('');
  const [categoryFilter, setCategory] = useState('');
  const [entityTypeFilter, setEntityTypeFilter] = useState('');
  const [page, setPage]             = useState(1);
  const PAGE_SIZE = 20;

  const { data, isLoading } = useQuery({
    queryKey: ['documents', page, search, categoryFilter, entityTypeFilter],
    queryFn: () => documentApi.getDocs({
      search:     search          || undefined,
      category:   categoryFilter  ? parseInt(categoryFilter) : undefined,
      entityType: entityTypeFilter ? parseInt(entityTypeFilter) : undefined,
      page,
      pageSize:   PAGE_SIZE,
    }),
  });

  const { data: stats } = useQuery({
    queryKey: ['documents-stats'],
    queryFn: () => documentApi.getStats(),
  });

  const del = useMutation({
    mutationFn: (id: string) => documentApi.deleteDoc(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['documents'] }),
  });

  const items: any[] = data?.items ?? [];
  const total: number = data?.total ?? 0;
  const totalPages = Math.ceil(total / PAGE_SIZE);

  const handleDownload = async (doc: any) => {
    try {
      const { url } = await documentApi.getPresignedUrl(doc.id);
      window.open(url, '_blank');
    } catch {
      // Fallback to direct download endpoint
      const a = document.createElement('a');
      a.href = documentApi.downloadUrl(doc.id);
      if (token) {
        // Can't set auth headers on anchor, so open in new tab
        window.open(documentApi.downloadUrl(doc.id), '_blank');
      } else {
        a.click();
      }
    }
  };

  const ICON_MAP: Record<string, string> = {
    'application/pdf': '📄',
    'image/': '🖼️',
    'video/': '🎥',
  };
  const getIcon = (contentType: string) => {
    for (const [prefix, icon] of Object.entries(ICON_MAP)) {
      if (contentType.startsWith(prefix)) return icon;
    }
    return '📁';
  };

  return (
    <div className="p-6 space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-800">Documents</h1>
          <p className="text-sm text-slate-500">{total} files · {stats?.totalSizeFormatted ?? '0 B'} used</p>
        </div>
        <button onClick={() => setShowUpload(true)}
          className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-sm font-medium">
          <Upload size={16} /> Upload
        </button>
      </div>

      {/* Stats cards */}
      {stats && (
        <div className="grid grid-cols-2 xl:grid-cols-4 gap-3">
          {[
            { label: 'Total Files',    value: stats.totalDocuments ?? 0 },
            { label: 'Uploaded Today', value: stats.uploadedToday ?? 0 },
            { label: 'Total Downloads', value: stats.totalDownloads ?? 0 },
            { label: 'Storage Used',   value: stats.totalSizeFormatted ?? '0 B' },
          ].map(({ label, value }) => (
            <div key={label} className="bg-white rounded-xl border border-slate-200 p-4">
              <p className="text-xl font-bold text-slate-800">{value}</p>
              <p className="text-xs text-slate-500 mt-0.5">{label}</p>
            </div>
          ))}
        </div>
      )}

      {/* Filters */}
      <div className="flex flex-wrap gap-2">
        <div className="relative">
          <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
          <input className="pl-8 pr-3 py-2 border border-slate-200 rounded-lg text-sm w-52 focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Search files..." value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} />
        </div>
        <select value={categoryFilter} onChange={e => { setCategory(e.target.value); setPage(1); }}
          className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
          <option value="">All Categories</option>
          {DOCUMENT_CATEGORIES.map(c => <option key={c.value} value={c.value}>{c.label}</option>)}
        </select>
        <select value={entityTypeFilter} onChange={e => { setEntityTypeFilter(e.target.value); setPage(1); }}
          className="border border-slate-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-600">
          <option value="">All Entity Types</option>
          {DOCUMENT_ENTITY_TYPES.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
        </select>
      </div>

      {/* Table */}
      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-slate-50 border-b border-slate-200">
            <tr>
              {['File','Category','Size','Related To','Uploaded By','Date',''].map(h => (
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
                  <FileText size={40} strokeWidth={1.5} />
                  <p className="font-medium text-slate-600">No documents found</p>
                  <p className="text-sm">Upload your first document to get started.</p>
                  <button onClick={() => setShowUpload(true)} className="mt-2 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm">
                    Upload Document
                  </button>
                </div>
              </td></tr>
            ) : items.map((doc: any) => (
              <tr key={doc.id} className="hover:bg-slate-50">
                <td className="px-4 py-3">
                  <div className="flex items-center gap-2">
                    <span className="text-lg leading-none">{getIcon(doc.contentType)}</span>
                    <div>
                      <p className="font-medium text-slate-800 text-xs">{doc.originalFileName}</p>
                      {doc.description && <p className="text-xs text-slate-400">{doc.description}</p>}
                    </div>
                  </div>
                </td>
                <td className="px-4 py-3">
                  <span className="text-xs bg-slate-100 text-slate-600 px-2 py-0.5 rounded-full">{doc.categoryName}</span>
                </td>
                <td className="px-4 py-3 text-xs text-slate-500">{doc.fileSizeFormatted}</td>
                <td className="px-4 py-3 text-xs text-slate-500">
                  {doc.entityType != null ? (
                    <span>{doc.entityType?.toString()} {doc.entityName ? `· ${doc.entityName}` : ''}</span>
                  ) : '—'}
                </td>
                <td className="px-4 py-3 text-xs text-slate-500">{doc.createdBy ?? '—'}</td>
                <td className="px-4 py-3 text-xs text-slate-400">{new Date(doc.createdAt).toLocaleDateString()}</td>
                <td className="px-4 py-3">
                  <div className="flex items-center gap-1">
                    <button onClick={() => handleDownload(doc)} title="Download"
                      className="p-1.5 text-slate-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg">
                      <Download size={14} />
                    </button>
                    <button onClick={() => { if (confirm(`Delete "${doc.originalFileName}"?`)) del.mutate(doc.id); }} title="Delete"
                      className="p-1.5 text-slate-400 hover:text-red-600 hover:bg-red-50 rounded-lg">
                      <Trash2 size={14} />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Pagination */}
      {totalPages > 1 && (
        <div className="flex items-center justify-between text-sm text-slate-600">
          <span>Page {page} of {totalPages} ({total} files)</span>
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

      {showUpload && <UploadModal onClose={() => setShowUpload(false)} />}
    </div>
  );
}
