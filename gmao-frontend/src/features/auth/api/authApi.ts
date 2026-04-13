import apiClient from '@/lib/api/apiClient';
import type { AuthResponse, LoginRequest, RegisterRequest } from '@/types';

// YARP Gateway rule:
//   /identity/{**catch-all}  →  /api/{**catch-all}  on localhost:5164
// AuthController has [Route("api/[controller]")]  →  api/auth
// So the full gateway URL is:  /identity/auth/login  etc.

export const authApi = {
  login:    (dto: LoginRequest)    => apiClient.post<AuthResponse>('/identity/auth/login',    dto).then(r => r.data),
  register: (dto: RegisterRequest) => apiClient.post<AuthResponse>('/identity/auth/register', dto).then(r => r.data),
  me:       ()                     => apiClient.get('/identity/auth/me').then(r => r.data),
  logout:   ()                     => apiClient.post('/identity/auth/logout'),
};
