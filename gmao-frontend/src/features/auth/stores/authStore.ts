import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import type { User, AuthResponse } from '@/types';

interface AuthState {
  user: User | null;
  token: string | null;
  isAuthenticated: boolean;
  // Use this after login/register — backend returns flat AuthResponse
  setAuthFromResponse: (r: AuthResponse) => void;
  logout: () => void;
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      user: null,
      token: null,
      isAuthenticated: false,
      setAuthFromResponse: (r) =>
        set({
          token: r.token,
          isAuthenticated: true,
          user: {
            id: r.userId,
            email: r.email,
            firstName: r.firstName,
            lastName: r.lastName,
            role: r.role || 'Technician',
            tenantId: r.tenantId,
          },
        }),
      logout: () => set({ user: null, token: null, isAuthenticated: false }),
    }),
    { name: 'auth-storage' },
  ),
);
