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
  updateStatus: (id: number, body: { newStatus: string; reason?: string }) =>
    api.patch(`/properties/${id}/status`, body),
  statistics: () => api.get('/properties/statistics'),
  import: (formData: FormData) => api.post('/properties/import', formData, { headers: { 'Content-Type': 'multipart/form-data' } }),
  downloadImportTemplate: () => api.get('/properties/import-template', { responseType: 'blob' }),
};

// ─── Customers ────────────────────────────────────────────────────────────────
export const customersApi = {
  list: (params?: Record<string, unknown>) => api.get('/customers', { params }),
  create: (body: Record<string, unknown>) => api.post('/customers', body),
  logActivity: (id: number, body: Record<string, unknown>) =>
    api.post(`/customers/${id}/activities`, body),
};

// ─── Transactions ─────────────────────────────────────────────────────────────
export const transactionsApi = {
  list: (params?: Record<string, unknown>) => api.get('/transactions', { params }),
  detail: (id: number) => api.get(`/transactions/${id}`),
  create: (body: Record<string, unknown>) => api.post('/transactions', body),
  updateStatus: (id: number, body: { decision: string; note?: string }) =>
    api.patch(`/transactions/${id}/status`, body),
  updateContractFile: (id: number, contractUrl: string) =>
    api.patch(`/transactions/${id}/contract-file`, { contractUrl }),
  downloadContractPdf: (id: number) =>
    api.get(`/transactions/${id}/contract-pdf`, { responseType: 'blob' }),
};

// ─── Commissions ──────────────────────────────────────────────────────────────
export const commissionsApi = {
  list: (params?: Record<string, unknown>) => api.get('/commissions', { params }),
};

// ─── Projects ─────────────────────────────────────────────────────────────────
export const projectsApi = {
  list: () => api.get('/projects'),
  detail: (id: number) => api.get(`/projects/${id}`),
  create: (data: any) => api.post('/projects', data),
  update: (id: number, data: any) => api.put(`/projects/${id}`, data),
  delete: (id: number) => api.delete(`/projects/${id}`),
  addSubdivision: (id: number, data: any) => api.post(`/projects/${id}/subdivisions`, data),
  updateSubdivision: (id: number, subId: number, data: any) => api.put(`/projects/${id}/subdivisions/${subId}`, data),
  deleteSubdivision: (id: number, subId: number) => api.delete(`/projects/${id}/subdivisions/${subId}`),
};

// ─── Campaigns ─────────────────────────────────────────────────────────────────
export const campaignsApi = {
  list: (params?: Record<string, unknown>) => api.get('/campaigns', { params }),
  stats: () => api.get('/campaigns/stats'),
  detail: (id: number) => api.get(`/campaigns/${id}`),
  create: (body: Record<string, unknown>) => api.post('/campaigns', body),
  update: (id: number, body: Record<string, unknown>) => api.patch(`/campaigns/${id}`, body),
  addLead: (id: number, body: { customerId: number; note?: string }) =>
    api.post(`/campaigns/${id}/leads`, body),
  removeLead: (id: number, customerId: number) =>
    api.delete(`/campaigns/${id}/leads/${customerId}`),
};

// ─── Search ───────────────────────────────────────────────────────────────────
export const searchApi = {
  globalSearch: (q: string) => api.get('/search', { params: { q } })
};

// ─── Account ──────────────────────────────────────────────────────────────────
export interface UserProfile {
  userId: number;
  fullName: string;
  email: string;
  phoneNumber?: string;
  avatarUrl?: string;
  role: string;
  createdAt: string;
  updatedAt: string;
}

export const accountApi = {
  /** Lấy thông tin profile của user đang đăng nhập */
  getProfile: () => api.get<{ success: boolean; data: UserProfile }>('/account/profile'),

  /** Cập nhật fullName, phoneNumber, avatarUrl */
  updateProfile: (body: { fullName: string; phoneNumber?: string; avatarUrl?: string }) =>
    api.patch('/account/profile', body),

  /** Đổi mật khẩu — cần xác thực currentPassword */
  changePassword: (body: { currentPassword: string; newPassword: string; confirmPassword: string }) =>
    api.post('/account/change-password', body),
};

// ─── Tasks ────────────────────────────────────────────────────────────────────
export const tasksApi = {
  list: (params?: Record<string, unknown>) => api.get('/tasks', { params }),
  detail: (id: number) => api.get(`/tasks/${id}`),
  create: (body: Record<string, unknown>) => api.post('/tasks', body),
  update: (id: number, body: Record<string, unknown>) => api.put(`/tasks/${id}`, body),
  delete: (id: number) => api.delete(`/tasks/${id}`),
  toggleComplete: (id: number) => api.patch(`/tasks/${id}/toggle`),
};
