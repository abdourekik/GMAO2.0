import { useState } from 'react';
import { User, Building, Shield, Bell } from 'lucide-react';
import { toast } from 'sonner';
import { useAuthStore } from '@/features/auth/stores/authStore';
import { Input } from '@/components/ui/index';
import { Button } from '@/components/ui/Button';

const TABS = [
  { id: 'profile',       label: 'Profile',       icon: User },
  { id: 'tenant',        label: 'Tenant',         icon: Building },
  { id: 'security',      label: 'Security',       icon: Shield },
  { id: 'notifications', label: 'Notifications',  icon: Bell },
];

export function SettingsPage() {
  const user = useAuthStore(s => s.user);
  const [tab, setTab] = useState('profile');

  // Profile form
  const [profile, setProfile] = useState({ firstName: user?.firstName ?? '', lastName: user?.lastName ?? '', email: user?.email ?? '' });
  // Security form
  const [security, setSecurity] = useState({ current: '', next: '', confirm: '' });
  // Notification prefs
  const [notifPrefs, setNotifPrefs] = useState({ emailWO: true, emailMaint: true, emailLowStock: false, browserAlerts: true, criticalOnly: false });

  const saveProfile = () => {
    if (!profile.firstName.trim() || !profile.lastName.trim()) { toast.error('Name fields are required'); return; }
    toast.success('Profile saved (UI only — connect to /identity/auth/update)');
  };

  const savePassword = () => {
    if (!security.current) { toast.error('Current password is required'); return; }
    if (security.next.length < 8) { toast.error('New password must be at least 8 characters'); return; }
    if (security.next !== security.confirm) { toast.error('Passwords do not match'); return; }
    toast.success('Password updated (UI only — connect to /identity/auth/change-password)');
    setSecurity({ current: '', next: '', confirm: '' });
  };

  return (
    <div className="p-6 max-w-3xl">
      <h1 className="text-xl font-bold text-slate-800 mb-6">Settings</h1>

      <div className="flex gap-6">
        {/* Sidebar tabs */}
        <nav className="w-44 flex-shrink-0">
          <div className="space-y-0.5">
            {TABS.map(({ id, label, icon: Icon }) => (
              <button key={id} onClick={() => setTab(id)}
                className={`w-full flex items-center gap-2.5 px-3 py-2.5 text-sm rounded-lg transition-colors text-left ${
                  tab === id ? 'bg-blue-50 text-blue-700 font-medium' : 'text-slate-600 hover:bg-slate-100'
                }`}>
                <Icon size={16} />
                {label}
              </button>
            ))}
          </div>
        </nav>

        {/* Content */}
        <div className="flex-1 bg-white rounded-xl border border-slate-200 p-6">
          {tab === 'profile' && (
            <div className="space-y-4">
              <h2 className="text-base font-semibold text-slate-800">Profile</h2>
              <div className="w-14 h-14 rounded-full bg-blue-500 flex items-center justify-center text-white text-xl font-bold">
                {profile.firstName[0]}{profile.lastName[0]}
              </div>
              <div className="grid grid-cols-2 gap-4">
                <Input label="First Name" value={profile.firstName} onChange={e => setProfile(p => ({ ...p, firstName: e.target.value }))} />
                <Input label="Last Name"  value={profile.lastName}  onChange={e => setProfile(p => ({ ...p, lastName:  e.target.value }))} />
              </div>
              <Input label="Email" type="email" value={profile.email} onChange={e => setProfile(p => ({ ...p, email: e.target.value }))} />
              <div>
                <label className="block text-xs font-medium text-slate-500 mb-1">Role</label>
                <div className="px-3 py-2 bg-slate-50 border border-slate-200 rounded-lg text-sm text-slate-500">{user?.role}</div>
              </div>
              <Button onClick={saveProfile}>Save Changes</Button>
            </div>
          )}

          {tab === 'tenant' && (
            <div className="space-y-4">
              <h2 className="text-base font-semibold text-slate-800">Tenant Information</h2>
              <div>
                <label className="block text-xs font-medium text-slate-500 mb-1">Tenant ID</label>
                <div className="px-3 py-2 bg-slate-50 border border-slate-200 rounded-lg text-xs font-mono text-slate-600 select-all">{user?.tenantId}</div>
              </div>
              <div className="flex items-center gap-3">
                <div>
                  <label className="block text-xs font-medium text-slate-500 mb-1">Plan</label>
                  <span className="inline-flex items-center px-3 py-1 bg-blue-100 text-blue-700 text-xs font-semibold rounded-full">Enterprise</span>
                </div>
                <div>
                  <label className="block text-xs font-medium text-slate-500 mb-1">Status</label>
                  <span className="inline-flex items-center px-3 py-1 bg-emerald-100 text-emerald-700 text-xs font-semibold rounded-full">Active</span>
                </div>
              </div>
            </div>
          )}

          {tab === 'security' && (
            <div className="space-y-4">
              <h2 className="text-base font-semibold text-slate-800">Change Password</h2>
              <Input label="Current Password" type="password" value={security.current} onChange={e => setSecurity(p => ({ ...p, current: e.target.value }))} />
              <Input label="New Password"     type="password" value={security.next}    onChange={e => setSecurity(p => ({ ...p, next:    e.target.value }))} />
              <Input label="Confirm Password" type="password" value={security.confirm} onChange={e => setSecurity(p => ({ ...p, confirm: e.target.value }))} />
              <Button onClick={savePassword}>Update Password</Button>
            </div>
          )}

          {tab === 'notifications' && (
            <div className="space-y-4">
              <h2 className="text-base font-semibold text-slate-800">Notification Preferences</h2>
              {[
                ['emailWO',      'Email: Work order updates'],
                ['emailMaint',   'Email: Maintenance reminders'],
                ['emailLowStock','Email: Low stock alerts'],
                ['browserAlerts','Browser push notifications'],
                ['criticalOnly', 'Critical alerts only'],
              ].map(([key, label]) => (
                <label key={key} className="flex items-center gap-3 cursor-pointer">
                  <input type="checkbox" checked={notifPrefs[key as keyof typeof notifPrefs]}
                    onChange={e => setNotifPrefs(p => ({ ...p, [key]: e.target.checked }))}
                    className="w-4 h-4 text-blue-600 rounded" />
                  <span className="text-sm text-slate-700">{label}</span>
                </label>
              ))}
              <Button onClick={() => toast.success('Preferences saved')}>Save Preferences</Button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
