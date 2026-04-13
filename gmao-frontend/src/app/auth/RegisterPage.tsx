import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { Eye, EyeOff, Zap, UserPlus } from 'lucide-react';
import { toast } from 'sonner';
import { authApi } from '@/features/auth/api/authApi';
import { useAuthStore } from '@/features/auth/stores/authStore';
import type { AxiosError } from 'axios';

const DEFAULT_TENANT = '00000000-0000-0000-0000-000000000001';

export function RegisterPage() {
  const navigate = useNavigate();
  const setAuthFromResponse = useAuthStore(s => s.setAuthFromResponse);
  const [showPw, setShowPw] = useState(false);
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', password: '', confirmPassword: '', tenantId: DEFAULT_TENANT });
  const [errors, setErrors] = useState<Record<string, string>>({});

  const mutation = useMutation({
    mutationFn: authApi.register,
    onSuccess: (data) => {
      setAuthFromResponse(data);
      toast.success(`Welcome, ${data.firstName}!`);
      navigate('/dashboard');
    },
    onError: (err: AxiosError<{ message?: string; errors?: Record<string, string[]> }>) => {
      const se = err.response?.data?.errors;
      if (se) {
        const flat: Record<string, string> = {};
        Object.entries(se).forEach(([k, v]) => { flat[k.toLowerCase()] = Array.isArray(v) ? v[0] : String(v); });
        setErrors(flat);
      }
      toast.error(err.response?.data?.message ?? 'Registration failed');
    },
  });

  const set = (k: keyof typeof form, v: string) => {
    setForm(f => ({ ...f, [k]: v }));
    setErrors(e => { const n = { ...e }; delete n[k]; return n; });
  };

  const submit = (e: React.FormEvent) => {
    e.preventDefault();
    const errs: Record<string, string> = {};
    if (!form.firstName.trim()) errs.firstName = 'Required';
    if (!form.lastName.trim())  errs.lastName  = 'Required';
    if (!form.email.trim())     errs.email     = 'Required';
    if (form.password.length < 8) errs.password = 'Min 8 characters';
    if (form.password !== form.confirmPassword) errs.confirmPassword = 'Passwords do not match';
    if (Object.keys(errs).length) { setErrors(errs); return; }
    mutation.mutate({ firstName: form.firstName, lastName: form.lastName, email: form.email, password: form.password, tenantId: form.tenantId });
  };

  const field = (k: keyof typeof form, label: string, type = 'text', ph = '') => (
    <div>
      <label className="block text-xs font-medium text-slate-500 mb-1">{label}</label>
      <input type={type} value={form[k]} onChange={e => set(k, e.target.value)} placeholder={ph}
        className={`w-full px-3 py-2.5 text-sm border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 transition-colors ${errors[k] ? 'border-red-400 bg-red-50' : 'border-slate-200'}`} />
      {errors[k] && <p className="mt-1 text-xs text-red-500">{errors[k]}</p>}
    </div>
  );

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-blue-950 flex items-center justify-center p-4">
      <div className="w-full max-w-md">
        <div className="text-center mb-8">
          <div className="inline-flex items-center justify-center w-14 h-14 bg-blue-500 rounded-2xl mb-4 shadow-lg shadow-blue-500/30">
            <Zap size={28} className="text-white" />
          </div>
          <h1 className="text-3xl font-bold text-white">GMAO 2.0</h1>
          <p className="text-slate-400 mt-1 text-sm">Create your account</p>
        </div>
        <div className="bg-white rounded-2xl shadow-2xl p-8">
          <h2 className="text-xl font-semibold text-slate-800 mb-6">Register</h2>
          <form onSubmit={submit} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              {field('firstName', 'First Name', 'text', 'John')}
              {field('lastName',  'Last Name',  'text', 'Doe')}
            </div>
            {field('email', 'Email', 'email', 'you@example.com')}
            <div>
              <label className="block text-xs font-medium text-slate-500 mb-1">Password</label>
              <div className="relative">
                <input type={showPw ? 'text' : 'password'} value={form.password} onChange={e => set('password', e.target.value)} placeholder="Min. 8 characters"
                  className={`w-full px-3 py-2.5 pr-10 text-sm border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${errors.password ? 'border-red-400 bg-red-50' : 'border-slate-200'}`} />
                <button type="button" onClick={() => setShowPw(v => !v)} className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600">
                  {showPw ? <EyeOff size={16} /> : <Eye size={16} />}
                </button>
              </div>
              {errors.password && <p className="mt-1 text-xs text-red-500">{errors.password}</p>}
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-500 mb-1">Confirm Password</label>
              <input type="password" value={form.confirmPassword} onChange={e => set('confirmPassword', e.target.value)} placeholder="••••••••"
                className={`w-full px-3 py-2.5 text-sm border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${errors.confirmPassword ? 'border-red-400 bg-red-50' : 'border-slate-200'}`} />
              {errors.confirmPassword && <p className="mt-1 text-xs text-red-500">{errors.confirmPassword}</p>}
            </div>
            <div>
              <label className="block text-xs font-medium text-slate-500 mb-1">Tenant ID</label>
              <input type="text" value={form.tenantId} onChange={e => set('tenantId', e.target.value)}
                className="w-full px-3 py-2.5 text-xs font-mono border border-slate-200 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 text-slate-500 bg-slate-50" />
            </div>
            <button type="submit" disabled={mutation.isPending}
              className="w-full flex items-center justify-center gap-2 py-2.5 bg-blue-600 hover:bg-blue-700 disabled:opacity-50 text-white font-medium text-sm rounded-lg transition-colors">
              {mutation.isPending
                ? <svg className="animate-spin h-4 w-4" viewBox="0 0 24 24" fill="none"><circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"/><path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8z"/></svg>
                : <UserPlus size={16} />}
              {mutation.isPending ? 'Creating…' : 'Create Account'}
            </button>
          </form>
          <p className="mt-5 text-center text-sm text-slate-500">
            Already have an account?{' '}
            <Link to="/login" className="text-blue-600 hover:underline font-medium">Sign in</Link>
          </p>
        </div>
      </div>
    </div>
  );
}
