import axios from 'axios';

const API_BASE = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:8080';

export const api = axios.create({
  baseURL: `${API_BASE}/api/v1`,
  headers: { 'Content-Type': 'application/json' },
});

// Attach JWT token to every request
api.interceptors.request.use((config) => {
  if (typeof window !== 'undefined') {
    const token = localStorage.getItem('access_token');
    if (token) config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auto-redirect to /login on 401
api.interceptors.response.use(
  (res) => res,
  (error) => {
    if (error.response?.status === 401 && typeof window !== 'undefined') {
      localStorage.removeItem('access_token');
      localStorage.removeItem('user_info');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// ─── Auth ─────────────────────────────────────────────────────────────────────
export interface LoginRequest { email: string; password: string; }
export interface UserInfo {
  userId: number;
  fullName: string;
  email: string;
  role: string;
  avatarUrl?: string;
}
export interface AuthResponse {
  success: boolean;
  message?: string;
  data?: {
    accessToken: string;
    refreshToken: string;
    expiresIn: number;
    user: UserInfo;
  };
}

export const authApi = {
  login: (body: LoginRequest) => api.post<AuthResponse>('/auth/login', body),
  me: () => api.get<{ success: boolean; data: UserInfo }>('/auth/me'),
  logout: () => api.post('/auth/logout'),
};

// ─── Properties ───────────────────────────────────────────────────────────────
export const propertiesApi = {
  list: (params?: Record<string, unknown>) => api.get('/properties', { params }),
  detail: (id: number) => api.get(`/properties/${id}`),
  updateStatus: (id: number, body: { status: string; reason?: string }) =>
    api.patch(`/properties/${id}/status`, body),
  statistics: () => api.get('/properties/statistics'),
};

// ─── Customers ────────────────────────────────────────────────────────────────
export const customersApi = {
  list: (params?: Record<string, unknown>) => api.get('/customers', { params }),
  create: (body: Record<string, unknown>) => api.post('/customers', body),
  logActivity: (id: number, body: Record<string, unknown>) =>
    api.post(`/customers/${id}/activities`, body),
};
